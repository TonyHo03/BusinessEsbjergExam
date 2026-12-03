import {expect, test} from "@playwright/test";
import {login, pickDates, randomWeekAhead, users} from "./helpers";

test("holiday is approved, the employee asks to cancel it, and accounting approves the cancellation", async ({page}) => {
    // Arrange: Mette søger to dage fri på Request holiday-siden
    const comment = `E2E ${Date.now()}`;
    const {start, end} = randomWeekAhead();
    await login(page, users.mette);
    await page.goto("/request-holidays");
    await pickDates(page, start, end);
    await page.getByPlaceholder("Add a short note...").fill(comment);
    await page.getByRole("button", {name: "Submit request"}).click();
    await expect(page).toHaveURL(/\/my-requests/);

    // Act: bogholderiet godkender
    await login(page, users.admin);
    await page.goto("/approvals");
    const pending = page.getByRole("row").filter({hasText: comment});
    await pending.getByRole("button", {name: "Approve request from Mette Jensen"}).click();
    await expect(pending).toHaveCount(0);

    // Act: Mette ser ferien som godkendt og beder om at få den annulleret
    await login(page, users.mette);
    await page.goto("/my-requests");
    const mine = page.getByRole("row").filter({hasText: comment});
    await expect(mine).toContainText("Approved");
    await mine.getByRole("button", {name: "Request cancellation"}).click();
    await expect(mine).toContainText("Cancellation requested");

    // Act: bogholderiet ser annulleringen og godkender den
    await login(page, users.admin);
    await page.goto("/approvals");
    const cancellation = page.getByRole("row").filter({hasText: comment});
    await expect(cancellation).toContainText("Wants to cancel this approved holiday");
    await cancellation.getByRole("button", {name: "Approve cancellation from Mette Jensen"}).click();
    await expect(cancellation).toHaveCount(0);

    // Assert: ferien står nu som annulleret hos Mette
    await login(page, users.mette);
    await page.goto("/my-requests");
    await expect(page.getByRole("row").filter({hasText: comment})).toContainText("Cancelled");
});