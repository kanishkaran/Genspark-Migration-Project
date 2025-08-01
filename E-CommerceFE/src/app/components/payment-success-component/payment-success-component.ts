import { ActivatedRoute } from '@angular/router';
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ShoppingCartService } from '../../services/shoppingCart/shopping-cart-service';

@Component({
  selector: 'app-payment-success',
  imports: [CommonModule],
  templateUrl: './payment-success-component.html',
})
export class PaymentSuccessComponent implements OnInit {
  orderDetails: any;
  isLoading = true;

  constructor(private route: ActivatedRoute, private orderService: ShoppingCartService) { }

  ngOnInit() {
    const token = this.route.snapshot.queryParamMap.get('token');
    if (token) {
      this.orderService.capture(token).subscribe({
        next: (res) => {
          this.orderDetails = res;
          this.isLoading = false;
        },
        error: (err) => {
          console.error(err);
          this.orderDetails = null;
          this.isLoading = false;
        }
      });
    }
  }
}
