import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductStockStatus } from './product-stock-status';

describe('ProductStockStatus', () => {
  let component: ProductStockStatus;
  let fixture: ComponentFixture<ProductStockStatus>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductStockStatus],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductStockStatus);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
