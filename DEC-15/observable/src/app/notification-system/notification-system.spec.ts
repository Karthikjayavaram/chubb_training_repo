import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NotificationSystem } from './notification-system';

describe('NotificationSystem', () => {
  let component: NotificationSystem;
  let fixture: ComponentFixture<NotificationSystem>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NotificationSystem],
    }).compileComponents();

    fixture = TestBed.createComponent(NotificationSystem);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
