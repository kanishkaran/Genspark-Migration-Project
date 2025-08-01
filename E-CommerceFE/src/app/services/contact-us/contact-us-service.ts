import { Injectable } from '@angular/core';
import { BaseService } from '../base.service';
import { ContactUs } from '../../models/contact-us.model';

@Injectable({
  providedIn: 'root'
})
export class ContactUsService  extends BaseService<ContactUs> {
  protected override endpoint: string = 'ContactUs';
  
}
