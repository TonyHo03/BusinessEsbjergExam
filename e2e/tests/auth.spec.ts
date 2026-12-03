import {expect, test} from "@playwright/test";
import {login, users} from "./helpers";

test("an employee logs in and cannot open admin pages", async ({page}) => {
    // Arrange: Mette logger ind som almindelig medarbejder
    await login(page, users.mette);
    await expect(page.getByText("Hi, Mette")).toBeVisible();

    // Act: hun prøver at gå direkte til en admin-side
    await page.goto("/usermanagement");

    // Assert: menuen viser den ikke, og hun bliver sendt tilbage til sit dashboard
    await expect(page.getByRole("link", {name: "User Management"})).toHaveCount(0);
    await expect(page).toHaveURL(/\/dashboard/);
});
