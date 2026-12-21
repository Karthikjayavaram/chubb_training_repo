import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Temperature } from './temperature';

describe('Temperature', () => {
 let component: Temperature;
  let fixture: ComponentFixture<Temperature>;

  beforeEach(() => {

    TestBed.configureTestingModule({
      imports: [Temperature]
    });

    fixture = TestBed.createComponent(Temperature);

    component = fixture.componentInstance;

    fixture.detectChanges();

  });
     
  it('should create the component', () => {

    expect(component).toBeTruthy(); // is not null or undefined

  });

  it('should have initial temperature of 24', () => {

    expect(component.temp()).toBe(24);

  });

  it('increase function should work', () => {
        let incButton = fixture.nativeElement.querySelector('#increase');
        incButton.click();
        fixture.detectChanges();
        expect(component.temp()).toBe(25);
  });

  it('decrease function should work', () => {
        let decButton = fixture.nativeElement.querySelector('#decrease');
        decButton.click();
        fixture.detectChanges();
        expect(component.temp()).toBe(23);
  });

  it('increase twice and reset to zero',
    () => {
        let incButton = fixture.nativeElement.querySelector('#increase');
        incButton.click();
        incButton.click();
        fixture.detectChanges();
        let resetButton = fixture.nativeElement.querySelector('#reset');
        resetButton.click();
        fixture.detectChanges();
        expect(component.temp()).toBe(24);
    }
  );

  it('increase when temperature is 30', 
    () => {
        component.temp.set(30);
        let incButton = fixture.nativeElement.querySelector('#increase');
        incButton.click();
        fixture.detectChanges();
        expect(component.temp()).toBe(30);
    }
  );

  it('decrease when temp is 16', 
    () => {
       
        let decButton = fixture.nativeElement.querySelector('#decrease');
        component.temp.set(16);
        fixture.detectChanges();
        decButton.click();
        fixture.detectChanges();
        expect(component.temp()).toBe(16);
    }
  );

  it('click the increase button should increment temperature', () => {
        let incButton = fixture.nativeElement.querySelector('#increase');
        incButton.click();
        fixture.detectChanges();
        expect(component.temp()).toBe(25);    
      });

  it('click the decrease button should decrement temperature', () => {
        let decButton = fixture.nativeElement.querySelector('#decrease');
        decButton.click();
        fixture.detectChanges();
        expect(component.temp()).toBe(23);    
      });

  it('click the reset button after increasing temperature', () => {
        let incButton = fixture.nativeElement.querySelector('#increase');
        incButton.click();
        fixture.detectChanges();
        let resetButton = fixture.nativeElement.querySelector('#reset');
        resetButton.click();
        fixture.detectChanges();
        expect(component.temp()).toBe(24);
      });

})


