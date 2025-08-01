import { CartItem } from "./product.model";


export interface OrderAddRequestDto {
  orderName: string
  customerName: string,
  customerPhone: string,
  customerEmail: '',
  customerAddress: ''
}

export interface PlaceOrderRequest {
  order: OrderAddRequestDto;
  carts: CartItem[];
}


export interface OrderDetail {
  orderDetailId: number;
  orderId: number;
  productId: number;
  productName: string;
  price: number;
  quantity: number;
}

export interface Order {
  id: number;
  orderName: string;
  customerName: string;
  customerPhone: string;
  customerEmail: string;
  customerAddress: string;
  orderDate: string;
  paymentType: string;
  status: string;
  orderDetails: {
    $id: string;
    $values: OrderDetail[];
  };
}

