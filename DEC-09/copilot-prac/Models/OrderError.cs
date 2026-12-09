namespace OrderManagement.Models;

enum OrderError
{
    None,
    DuplicateId,
    TotalOverflow,
    NotFound,
    InvalidStatusTransition
}
