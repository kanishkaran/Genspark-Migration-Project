import { Component, Input } from '@angular/core';
import { ProductModel } from '../../models/product.model';

@Component({
  selector: 'app-product',
  imports: [],
  templateUrl: './product.html',
  styleUrl: './product.css'
})
export class Product {
  @Input() product: ProductModel | null = null;
  addToCart(): void {
    const cart = JSON.parse(sessionStorage.getItem('cart') || '{}');
    const id = this.product?.productId;

    if (cart[id!]) {
      cart[id!].quantity += 1;
    } else {
      cart[id!] = { productId: id, quantity: 1 };
    }

    sessionStorage.setItem('cart', JSON.stringify(cart));
  }
}
