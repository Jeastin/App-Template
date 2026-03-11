import { BaseModel } from "./BaseModel";

export class LoginRequest extends BaseModel {
  username: string = '';
  password: string = '';
}