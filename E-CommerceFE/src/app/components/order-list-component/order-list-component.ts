import { Component, OnInit } from '@angular/core';
import { Order } from '../../models/order.model';
import { OrderService } from '../../services/order/order-service';
import { DataTableComponent } from "../../shared/data-table-component/data-table-component";
import { Router } from '@angular/router';


@Component({
  selector: 'app-order-list',
  templateUrl: './order-list-component.html',
  styleUrls: ['./order-list-component.css'],
  imports: [DataTableComponent]
})
export class OrderListComponent implements OnInit {

  orders: Order[] = [];

  columns = [
    { key: 'orderDate', label: 'Order Date' },
    { key: 'paymentType', label: 'Payment Type' },
    { key: 'status', label: 'Status' },
    { key: 'customerName', label: 'Customer Name' },
    { key: 'customerPhone', label: 'Phone' },
    { key: 'customerEmail', label: 'Email' },
    { key: 'customerAddress', label: 'Address' }
  ];

  actions = [
    { key: 'details', label: 'Details', icon: 'bi bi-eye' }
  ];

  constructor(private orderService: OrderService, private router: Router) { }

  ngOnInit(): void {
    this.orderService.getAll({ page: 1, pageSize: 100 }).subscribe((res: any) => {
      this.orders = res.$values || [];
      console.log(this.orders)
    });
  }

  onAction(event: { action: string, row: Order }): void {
    if (event.action === 'details') {
      this.router.navigate(['/home/orders', 'detail']);
      localStorage.setItem('selectedOrder', JSON.stringify(event.row));
    }
  }
  downloadFile(blob: Blob, filename: string) {
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.click();
    window.URL.revokeObjectURL(url);
  }

  exportPdf() {
    this.orderService.exportPdf().subscribe({
      next: (blob) => {
        alert('downloading')
        this.downloadFile(blob, 'Orders.pdf');
      },
      error: (err) => {
        alert(err.message)
      }
    })
  }
}
