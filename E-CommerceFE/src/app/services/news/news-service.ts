import { Injectable } from '@angular/core';
import { BaseService } from '../base.service';
import { AddNews, NewsModel } from '../../models/news.model';

@Injectable({
  providedIn: 'root'
})
export class NewsService extends BaseService<NewsModel, AddNews> {
  protected override endpoint: string = 'News';

  exportCsv() {
    return this.http.get(`${this.apiUrl}/${this.endpoint}/export/csv`, { responseType: 'blob' });
  }

  exportExcel() {
    return this.http.get(`${this.apiUrl}/${this.endpoint}/export/excel`, { responseType: 'blob' });
  }

}
