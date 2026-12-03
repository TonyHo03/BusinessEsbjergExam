import {expect, type Page} from "@playwright/test";

export const API = "http://localhost:5265";

// Brugerne findes i udviklingsdatabasen: admin fra appsettings.Development.json, Mette fra init.sql
export const users = {
    admin: {email: "admin@businessesbjerg.com", password: "admin123"},
    mette: {email: "mette@businessesbjerg.com", password: "mette123"},
};

type User = {email: string, password: string};

export async function login(page: Page, user: User) {
    await page.context().clearCookies();
    await page.goto("/login");
    await page.locator('input[type="email"]').fill(user.email);
    await page.locator('input[type="password"]').fill(user.password);
    await page.getByRole("button", {name: "Sign In"}).click();
    await expect(page).not.toHaveURL(/\/login/);
}

const iso = (d: Date) => d.toLocaleDateString("sv-SE"); // YYYY-MM-DD i lokal tid

// Tirsdag og onsdag i ugen `weeksAhead` uger fra nu
export function tuesdayAndWednesday(weeksAhead: number) {
    const date = new Date();
    date.setDate(date.getDate() + 7 * weeksAhead);
    while (date.getDay() !== 2) date.setDate(date.getDate() + 1);
    const start = iso(date);
    date.setDate(date.getDate() + 1);
    return {start, end: iso(date)};
}

// 6–40 uger ude, så varslet er overholdt, og to kørsler ikke rammer de samme dage
export function randomWeekAhead() {
    return tuesdayAndWednesday(6 + Math.floor(Math.random() * 35));
}

// Vælger start og slut i kalenderen på Request holiday-siden
export async function pickDates(page: Page, start: string, end: string) {
    for (const date of [start, end]) {
        const day = page.locator(`[data-day="${date}"]:not([data-outside]) button`);
        for (let i = 0; i < 24 && !(await day.isVisible()); i++)
            await page.getByRole("button", {name: "Go to the Next Month"}).click();
        await day.click();
    }
}