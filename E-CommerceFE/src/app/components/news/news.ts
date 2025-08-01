import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth/auth.service';
import { NewsService } from '../../services/news/news-service';
import { NewsModel } from '../../models/news.model';
import { DataTableComponent } from "../../shared/data-table-component/data-table-component";

@Component({
  selector: 'app-news',
  imports: [DataTableComponent],
  templateUrl: './news.html',
  styleUrl: './news.css'
})
export class News implements OnInit {
  handlePageChange($event: number) {
    throw new Error('Method not implemented.');
  }
  handleAdd() {
    throw new Error('Method not implemented.');
  }
  handleAction($event: { action: string; row: any; }) {
    throw new Error('Method not implemented.');
  }
  newsData: NewsModel[] = [];
  isAdmin: boolean = false;
  columns = [
    { key: 'newsId', label: 'ID' },
    { key: 'userId', label: 'User ID' },
    { key: 'title', label: 'Title' },
    { key: 'shortDescription', label: 'Short Description' },
    { key: 'image', label: 'Image', type: 'image' },
    { key: 'content', label: 'Content' },
    { key: 'createdDate', label: 'Created Date' },
    { key: 'status', label: 'Status' }
  ];


  actions = [
    { key: 'edit', label: 'Edit', icon: 'bi bi-pencil' },
    { key: 'delete', label: 'Delete', icon: 'bi bi-trash', showIf: (u: any) => !u.disabled }
  ];

  constructor(
    private authService: AuthService,
    private newsService: NewsService
  ) { }

  ngOnInit() {
    this.newsService.getAll({ page: 1, pageSize: 100 }).subscribe({
      next: (data: any) => {
        console.log(data.$values)
        this.newsData = data.$values
        this.isAdmin = this.authService.isAdmin();
      }
    })
  }

  downloadFile(blob: Blob, filename: string) {
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.click();
    window.URL.revokeObjectURL(url);
  }

  exportCsv() {
    this.newsService.exportCsv().subscribe(blob => {
      this.downloadFile(blob, 'news.csv');
    });
  }

  exportExcel() {
    this.newsService.exportExcel().subscribe(blob => {
      this.downloadFile(blob, 'news.xlsx');
    });
  }

}
