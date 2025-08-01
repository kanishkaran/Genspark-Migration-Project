import { Injectable } from '@angular/core';
import { BaseService } from '../base.service';
import { Order, OrderAddRequestDto } from '../../models/order.model';

@Injectable({
  providedIn: 'root'
})
export class OrderService extends BaseService<Order, OrderAddRequestDto>{
  protected override endpoint: string = 'Order';
  

  exportPdf(){
    return this.http.get(`${this.apiUrl}/${this.endpoint}/export`, { responseType: 'blob' })
  }
}
