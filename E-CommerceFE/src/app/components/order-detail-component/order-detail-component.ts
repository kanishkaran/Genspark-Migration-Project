import { Component, OnInit } from '@angular/core';
import { Order, OrderDetail } from '../../models/order.model';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-order-detail',
  imports: [CommonModule, RouterLink],
  templateUrl: './order-detail-component.html',
  styleUrls: ['./order-detail-component.css']
})
export class OrderDetailComponent implements OnInit {
  order!: any;
  orderDetails: OrderDetail[]  = [];

  ngOnInit(): void {
    const stored = localStorage.getItem('selectedOrder');
    if (stored) {
      this.order = JSON.parse(stored);
      console.log(this.order)
      this.orderDetails = this.order.orderDetails.$values
      console.log(this.orderDetails)
    }
  }

  get formattedDate(): string {
    return new Date(this.order.orderDate).toLocaleDateString();
  }

  getTotal(): number {
    return this.orderDetails.reduce((acc: number, d: { price: number; quantity: number; }) => acc + (d.price * d.quantity), 0);
  }
}
