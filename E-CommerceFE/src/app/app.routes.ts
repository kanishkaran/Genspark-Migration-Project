import { Routes } from '@angular/router';
import { Auth } from './components/auth/auth';
import { Layout } from './shared/layout/layout';
import { AuthGaurd } from './guards/Auth/auth-guard';
import { Category } from './components/category/category';
import { News } from './components/news/news';
import { Products } from './components/products/products';
import { Cart } from './components/cart/cart';
import { OrderListComponent } from './components/order-list-component/order-list-component';
import { OrderDetailComponent } from './components/order-detail-component/order-detail-component';
import { ContactUsComponent } from './components/contact-us/contact-us';
import { PaymentSuccessComponent } from './components/payment-success-component/payment-success-component';
import { Colors } from './components/colors/colors';
import { Models } from './components/models/models';

export const routes: Routes = [

    { path: '', component: Auth },
    {
        path: 'home', component: Layout, canActivate: [AuthGaurd],
        children: [
            { path: 'category', component: Category },
            { path: 'news', component: News },
            { path: 'manage-color', component: Colors },
            { path: 'model', component: Models },
            { path: 'products', component: Products },
            { path: 'products/:category', component: Products },
            { path: 'cart', component: Cart },
            { path: 'payment-success', component: PaymentSuccessComponent },
            { path: 'orders', component: OrderListComponent },
            { path: 'contact', component: ContactUsComponent },
            { path: 'orders/detail', component: OrderDetailComponent },
            { path: '', redirectTo: 'products', pathMatch: 'full' }
        ]
    }

];
