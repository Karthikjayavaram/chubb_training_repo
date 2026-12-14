import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DayOfTheWeek } from './day-of-the-week';

describe('DayOfTheWeek', () => {
  let component: DayOfTheWeek;
  let fixture: ComponentFixture<DayOfTheWeek>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DayOfTheWeek],
    }).compileComponents();

    fixture = TestBed.createComponent(DayOfTheWeek);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
