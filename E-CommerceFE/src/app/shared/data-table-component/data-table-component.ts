import { CommonModule } from '@angular/common';
import { Component, Input, Output, EventEmitter, OnChanges } from '@angular/core';

@Component({
  selector: 'app-data-table',
  imports: [CommonModule],
  templateUrl: './data-table-component.html',
  styleUrls: ['./data-table-component.css']
})
export class DataTableComponent implements OnChanges {
  @Input() columns: TableColumn[] = [];
  @Input() data: any[] = [];
  @Input() actions: TableAction[] = [];

  @Input() pageSize = 10;
  @Input() page = 1;
  @Input() showAdd = true;
  @Input() addLabel = 'Add New';

  @Output() actionClicked = new EventEmitter<{ action: string, row: any }>();

  @Output() addClicked = new EventEmitter<void>();

  pagedData: any[] = [];
  totalPages = 1;

  ngOnChanges(): void {
    this.updatePagedData();
  }

  updatePagedData(): void {
    this.totalPages = Math.ceil(this.data.length / this.pageSize) || 1;
    const start = (this.page - 1) * this.pageSize;
    this.pagedData = this.data.slice(start, start + this.pageSize);
  }

  changePage(page: number): void {
    if (page < 1 || page > this.totalPages) return;
    this.page = page;
    this.updatePagedData();
  }

  onActionClick(actionKey: string, row: any): void {
    this.actionClicked.emit({ action: actionKey, row });
  }

  paginationArray(): number[] {
    return Array.from({ length: this.totalPages }, (_, i) => i + 1);
  }


  onAdd(): void {
    this.addClicked.emit();
  }
}

export interface TableColumn {
  key: string;
  label: string;
  type? : string
}

export interface TableAction {
  key: string;
  label: string;
  icon?: string;
  showIf?: (row: any) => boolean;
}
