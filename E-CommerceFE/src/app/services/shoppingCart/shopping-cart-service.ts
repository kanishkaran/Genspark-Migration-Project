import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environment/environment';
import { PlaceOrderRequest } from '../../models/order.model';
import { CartItem } from '../../models/product.model';

@Injectable({
  providedIn: 'root'
})
export class ShoppingCartService {
  baseUrl: string = `${environment.apiUrl}/ShoppingCart`
  constructor(private http: HttpClient) { }

  checkout(payload: PlaceOrderRequest) {
    return this.http.post(this.baseUrl, payload)
  }

  checkoutWithPaypal(cart: CartItem[]){
    return this.http.post(`${this.baseUrl}/create-order`, cart)
  }

  capture(token :string) {
    return this.http.post(`${this.baseUrl}/capture-order/${token}`, {})
  }

}
