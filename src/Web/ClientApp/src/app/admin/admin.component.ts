import { Component } from '@angular/core';

@Component({
  standalone: false,
  selector: 'app-admin',
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.scss']
})
export class AdminComponent {
  selectedMenu = 'statuses';

  selectMenu(menu: string): void {
    this.selectedMenu = menu;
  }
}
