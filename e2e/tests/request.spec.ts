import {expect, test} from "@playwright/test";
import {login, pickDates, randomWeekAhead, tuesdayAndWednesday, users} from "./helpers";

test("an employee sees why a request is not allowed, and a valid request ends up in my requests", async ({page}) => {
    // Arrange
    await login(page, users.mette);

    // Act: næste uge er for tidligt, almindelig ferie kræver 1 måneds varsel
    await page.goto("/request-holidays");
    const tooSoon = tuesdayAndWednesday(1);
    await pickDates(page, tooSoon.start, tooSoon.end);

    // Assert: fejlen vises, og knappen er spærret
    await expect(page.getByText(/requires 1 month\(s\) notice/)).toBeVisible();
    await expect(page.getByRole("button", {name: "Submit request"})).toBeDisabled();

    // Act: med nok varsel kan den sendes
    const comment = `E2E ${Date.now()}`;
    const later = randomWeekAhead();
    await page.goto("/request-holidays");
    await pickDates(page, later.start, later.end);
    await page.getByPlaceholder("Add a short note...").fill(comment);
    await page.getByRole("button", {name: "Submit request"}).click();

    // Assert: den står som afventende under My requests
    await expect(page).toHaveURL(/\/my-requests/);
    const row = page.getByRole("row").filter({hasText: comment});
    await expect(row).toContainText("Pending");

    // Ryd op, så dagene er frie til næste kørsel
    await row.getByRole("button", {name: "Withdraw"}).click();
    await expect(row).toContainText("Cancelled");
});