import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RatesWrapperComponent } from './rates-wrapper.component';

describe('RatesWrapperComponent', () => {
  let component: RatesWrapperComponent;
  let fixture: ComponentFixture<RatesWrapperComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RatesWrapperComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RatesWrapperComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
