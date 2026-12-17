import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PoliciesWebsite } from './policies-website';

describe('PoliciesWebsite', () => {
  let component: PoliciesWebsite;
  let fixture: ComponentFixture<PoliciesWebsite>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PoliciesWebsite],
    }).compileComponents();

    fixture = TestBed.createComponent(PoliciesWebsite);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
