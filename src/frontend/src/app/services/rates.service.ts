import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config';

@Injectable({
    providedIn: 'root'
})
export class APIService {
    private apiUrl = API_CONFIG.apiUrl;

    constructor(private http: HttpClient) { }

    getRates({ sortBy, order }: { sortBy?: string, order?: string }): Observable<any> {
        if (sortBy && order) {
            return this.http.get<any>(`${this.apiUrl}/sorted`, {
                params: { sortBy, order }
            });
        }

        return this.http.get<any>(`${this.apiUrl}/all`);
    }

    getSearch({ year, month }: { year: number, month: number }): Observable<any> {
        return this.http.get<any>(`${this.apiUrl}/search`, {
            params: { year, month }
        })
    }

    getForecastDiffMatrix(): Observable<any> {
        return this.http.get<any>(`${this.apiUrl}/forecast-diff-matrix`)
    }

}
