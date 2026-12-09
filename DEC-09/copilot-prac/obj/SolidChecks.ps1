param([switch]$RecordBaseline)

$ErrorActionPreference = 'Stop'
$cases = @(
    @{
        Name = 'Operations'
        Inputs = @('2','1','Alice','Keyboard','2','25','10','1','Bob','Mouse','1','10','0','2','3','1','4','1','3','1','4','1','6','1','6','2','3','2','6','2','4','2','1','Carol','Monitor','1','100','100','1','Dave','Pen','1','0.05','10','1','Eve','Book','2','40','12.5','2','3','99','4','99','6','99','5')
        Expected = @('No orders found.','Total: 45.00 | Status: Pending','Order 1 canceled successfully.','Total: 45.00 | Status: Canceled','Order 1 is already Canceled and cannot be changed.','Order 2 completed successfully.','Order 2 is already Completed and cannot be changed.','Subtotal: 100.00 | Total: 0.00','Subtotal: 0.05 | Total: 0.05','Discount: 12.5% | Subtotal: 80.00 | Total: 70.00','Order 99 not found.','Goodbye!')
    },
    @{
        Name = 'Validation'
        Inputs = @('9','1','','   ','Alice','   ','Book','abc','0','-1','2147483648','1','abc','-1','0','','abc','-1','101','0','3','0','abc','1','5')
        Expected = @('Invalid option. Please choose 1 through 6.','Please enter a non-empty value.','Please enter a positive whole number.','Please enter a non-negative unit price.','Please enter a discount percentage between 0 and 100.','Order ID: 1 | Customer: Alice | Product: Book | Quantity: 1 | Unit price: 0.00 | Discount: 0% | Subtotal: 0.00 | Total: 0.00 | Status: Pending')
    },
    @{
        Name = 'OverflowAndIDs'
        Inputs = @('1','Alice','Large','2','79228162514264337593543950335','0','2','1','Bob','Book','1','10','0','2','5')
        Expected = @('Order total is too large. Order was not created.','No orders found.','Order created successfully. Order ID: 2','Order ID: 2 | Customer: Bob')
    },
    @{
        Name = 'CreationEOF'
        Inputs = @('1','Alice','Book','1','10')
        Expected = @('Discount percentage')
    },
    @{
        Name = 'StatusEOF'
        Inputs = @('1','Alice','Book','1','10','0','4')
        Expected = @('Order created successfully. Order ID: 1','Order ID: ')
    }
)

$baselinePath = Join-Path $PSScriptRoot 'solid-baseline.json'
$results = @{}
if (-not $RecordBaseline) {
    $baseline = Get-Content $baselinePath -Raw | ConvertFrom-Json
}
foreach ($case in $cases) {
    $output = ($case.Inputs -join "`n") | dotnet run --project .\OrderManagement.csproj --no-build
    if ($LASTEXITCODE -ne 0) { throw "$($case.Name) failed to run." }
    $text = $output -join "`n"
    foreach ($expected in $case.Expected) {
        if (-not $text.Contains($expected)) { throw "$($case.Name) missing: $expected`n$text" }
    }
    if (-not $RecordBaseline -and $text -cne $baseline.($case.Name)) {
        throw "$($case.Name) console output changed from the baseline."
    }
    $results[$case.Name] = $text
    Write-Host "PASS: $($case.Name)"
}
if ($RecordBaseline) {
    $results | ConvertTo-Json | Set-Content $baselinePath -Encoding UTF8
    Write-Host 'Baseline recorded.'
} else {
    Write-Host 'All console transcripts match the pre-refactor baseline exactly.'
}
