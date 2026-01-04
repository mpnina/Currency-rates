import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ForecastDiffMatrixComponent } from './forecast-diff-matrix.component';

describe('DifferenceRateMatrixComponent', () => {
  let component: ForecastDiffMatrixComponent;
  let fixture: ComponentFixture<ForecastDiffMatrixComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ForecastDiffMatrixComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ForecastDiffMatrixComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
