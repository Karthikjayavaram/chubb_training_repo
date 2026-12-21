import { TestBed } from '@angular/core/testing';
import { Lms } from './lms';

describe('Lms', () => {
  let service: Lms;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Lms);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should return the correct number of available books', () => {
    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should add books correctly', () => {
    service.addBooks(10);
    expect(service.getAvailableBooks()).toBe(60);
  });

  it('should borrow books correctly', () => {
    service.borrowBooks(5);
    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should throw error when borrowing more books than available', () => {
    expect(() => service.borrowBooks(60)).toThrow('Not enough books available');
  });

  it('should return books correctly', () => {
     service.borrowBooks(10);
    service.returnBooks(5);
    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should check availability correctly', () => {
    expect(service.isAvailable(20)).toBe(true);
    
  });

  it('should check availability correctly for unavailable books', () => {
    expect(service.isAvailable(100)).toBe(false);
  });

  it('attempt to add negative number of books', () => {
    expect(() => service.addBooks(-5)).toThrow('Cannot add negative number of books');
  });
});
