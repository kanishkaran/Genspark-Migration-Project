import { Component, OnInit } from '@angular/core';
import { CartItem, ProductModel } from '../../models/product.model';
import { ProductService } from '../../services/product/product-service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OrderAddRequestDto } from '../../models/order.model';
import { ShoppingCartService } from '../../services/shoppingCart/shopping-cart-service';


@Component({
  selector: 'app-cart',
  imports: [FormsModule, CommonModule],
  templateUrl: './cart.html',
  styleUrls: ['./cart.css']
})
export class Cart implements OnInit {
  cartItems: { product: ProductModel, quantity: number }[] = [];
  total: number = 0;
  showCheckoutForm: boolean = false;
  orderData: OrderAddRequestDto = {
    orderName: 'Order_' + Date.now(),
    customerName: '',
    customerPhone: '',
    customerEmail: '',
    customerAddress: ''
  };

  constructor(private productService: ProductService, private orderService: ShoppingCartService) { }

  ngOnInit(): void {
    const stored = sessionStorage.getItem('cart');
    if (stored) {
      const items: CartItem[] = JSON.parse(stored);
      console.log(items)
      for (const key of Object.keys(items)) {
        const { productId, quantity } = items[key as any];


        this.productService.getById(productId as number).subscribe(product => {
          console.log(product)
          this.cartItems.push({ product, quantity: quantity });
          this.calculateTotal();
        });
      }
    }


  }


  removeItem(productId: number) {
    const cart = JSON.parse(sessionStorage.getItem('cart') || '{}');
    delete cart[productId];
    sessionStorage.setItem('cart', JSON.stringify(cart));
    this.cartItems = this.cartItems.filter(item => item.product.productId != productId);
    this.calculateTotal();
  }

  calculateTotal(): void {
    this.total = this.cartItems.reduce((acc, item) => acc + (item.product.price * item.quantity), 0);
  }
  onQuantityChange(productId: number, quantity: number) {

    const cart = JSON.parse(sessionStorage.getItem('cart') || '{}');
    if (cart[productId]) {
      cart[productId].quantity = quantity;
      sessionStorage.setItem('cart', JSON.stringify(cart));
    }

    this.calculateTotal();
  }

  toggleCheckout() {
    this.showCheckoutForm = !this.showCheckoutForm;
    if (this.cartItems.length == 0) {
      this.showCheckoutForm = false;
    }
  }

  placeOrder() {
    console.log(this.orderData)
    const carts = this.cartItems.map(item => ({
      productId: item.product.productId,
      quantity: item.quantity
    }));

    const payload = {
      order: this.orderData,
      carts: carts
    };

    console.log(payload)
    this.orderService.checkout(payload).subscribe({
      next: (res) => {
        alert('Order placed successfully!');
        sessionStorage.removeItem('cart');
        this.cartItems = [];
        this.total = 0;
        this.showCheckoutForm = false;
      },
      error: (err) => {
        console.error(err);
        alert('Failed to place order.');
      }
    });
  }

  checkoutWithPayPal() {
    const carts = this.cartItems.map(item => ({
      productId: item.product.productId,
      quantity: item.quantity
    }));

    this.orderService.checkoutWithPaypal(carts).subscribe({
      next: (res: any) => {
        sessionStorage.removeItem('cart');
        this.cartItems = [];
        this.total = 0;
        const approveLink = res.links?.find((link: any) => link.rel === 'approve')?.href;
        if (approveLink) {
          window.location.href = approveLink;
        } else {
          alert('Approval link not found.');
        }
      },
      error: (err) => {
        console.error(err);
        alert('Failed to initiate PayPal checkout.');
      }
    });
  }


}
