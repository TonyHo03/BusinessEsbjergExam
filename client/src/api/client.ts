import {Api} from "./Api.ts";

// I produktion serverer API'et selv klienten, så kaldene går til samme domæne
const baseUrl = process.env.NODE_ENV === "production" ? "" : "http://localhost:5265";

export const api = new Api({baseUrl, baseApiParams: {credentials: "include"}});