import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Product } from './product';
import { Discount } from '../discount'; 
import { describe, it, expect, vi } from 'vitest';


describe('Product', () => {

  let mockProductService: {
    getDiscountPercentage: ReturnType<typeof vi.fn>;
  };

  let component: Product;

  beforeEach(async () => {

    // Create mock service
    mockProductService = {
      getDiscountPercentage: vi.fn()
    };

    // Configure testing environment
    await TestBed.configureTestingModule({
      imports: [Product],
      providers: [
        {
          provide: Discount,
          useValue: mockProductService
        }
      ]
    }).compileComponents();

    // Create component
    const fixture = TestBed.createComponent(Product);
    component = fixture.componentInstance;

  });

  it('should return final price after 10% discount', () => {

    mockProductService.getDiscountPercentage.mockReturnValue(10);

    component.calculateFinalPrice();

    expect(component.price()).toBe(1800);

    expect(mockProductService.getDiscountPercentage)
      .toHaveBeenCalled();

  });

  it('should return final price after 25% discount', () => {

    mockProductService.getDiscountPercentage.mockReturnValue(25);

    component.calculateFinalPrice();

    expect(component.price()).toBe(1500);

  });

  it('should return final price after 0% discount', () => {

    mockProductService.getDiscountPercentage.mockReturnValue(0);

    component.calculateFinalPrice();

    expect(component.price()).toBe(2000);

  });

  it('should return final price after 50% discount', () => {

    mockProductService.getDiscountPercentage.mockReturnValue(50);

    component.calculateFinalPrice();

    expect(component.price()).toBe(1000);

  });

  it('should return final price after 100% discount', () => {

    mockProductService.getDiscountPercentage.mockReturnValue(100);

    component.calculateFinalPrice();

    expect(component.price()).toBe(0);

  });

});