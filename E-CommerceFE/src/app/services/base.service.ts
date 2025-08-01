import { Injectable } from '@angular/core';
import { environment } from '../../environment/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { QueryParams } from '../models/api.model';

@Injectable({
  providedIn: 'root'
})
export abstract class BaseService<T, TCreate = T, TUpdate = TCreate> {
  protected abstract endpoint: string;
  protected apiUrl = environment.apiUrl;

  constructor(protected http: HttpClient) { }

  getAll(queryParams?: QueryParams): Observable<T[]> {
    let params = new HttpParams();

    if (queryParams) {
      if (queryParams.page) params = params.set('page', queryParams.page.toString());
      if (queryParams.pageSize) params = params.set('pageSize', queryParams.pageSize.toString());
    }

    return this.http.get<T[]>(`${this.apiUrl}/${this.endpoint}`, { params });
  }

  getById(id: number): Observable<T> {
    return this.http.get<T>(`${this.apiUrl}/${this.endpoint}/${id}`);
  }

  create(item: TCreate): Observable<T> {
    return this.http.post<T>(`${this.apiUrl}/${this.endpoint}`, item);
  }

  update(id: string, item: TUpdate): Observable<T> {
    return this.http.put<T>(`${this.apiUrl}/${this.endpoint}/${id}`, item);
  }

  delete(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${this.endpoint}/${id}`);
  }
}