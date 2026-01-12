import { writeFileSync } from "fs";

let out = "";

// Helper
const esc = (s) => `\x1b[${s}m`;
const reset = esc("0");

// --- Styles ---
out += "=== STYLES ===\n";
out += `${esc("1")}BOLD${reset} `;
out += `${esc("2")}DIM${reset} `;
out += `${esc("3")}ITALIC${reset} `;
out += `${esc("4")}UNDERLINE${reset} `;
out += `${esc("5")}BLINK${reset} `;
out += `${esc("7")}INVERSE${reset} `;
out += `${esc("9")}STRIKE${reset}\n\n`;

// --- Couleurs standards FG ---
out += "=== COULEURS STANDARD (FOREGROUND) ===\n";
for (let c = 30; c <= 37; c++) out += `${esc(c)} ${c} ${reset}`;
for (let c = 90; c <= 97; c++) out += `${esc(c)} ${c} ${reset}`;
out += "\n\n";

// --- Couleurs standards BG ---
out += "=== COULEURS STANDARD (BACKGROUND) ===\n";
for (let c = 40; c <= 47; c++) out += `${esc(c)} ${c} ${reset}`;
for (let c = 100; c <= 107; c++) out += `${esc(c)} ${c} ${reset}`;
out += "\n\n";

// --- Combinaisons FG / BG ---
out += "=== COMBINAISONS FG / BG ===\n";
for (let fg = 30; fg <= 37; fg++) {
    for (let bg = 40; bg <= 47; bg++) {
        out += `${esc(`1;${fg};${bg}`)} ${fg}/${bg} ${reset}`;
    }
    out += "\n";
}
out += "\n";

// --- Palette 256 couleurs FG ---
out += "=== PALETTE 256 COULEURS (FG) ===\n";
for (let i = 0; i < 256; i++) {
    out += `${esc(`38;5;${i}`)}${String(i).padStart(3, " ")} ${reset}`;
    if ((i + 1) % 16 === 0) out += "\n";
}
out += "\n";

// --- Palette 256 couleurs BG ---
out += "=== PALETTE 256 COULEURS (BG) ===\n";
for (let i = 0; i < 256; i++) {
    out += `${esc(`48;5;${i}`)}${String(i).padStart(3, " ")} ${reset}`;
    if ((i + 1) % 16 === 0) out += "\n";
}
out += "\n";

// --- TrueColor RGB ---
out += "=== TRUECOLOR RGB (24-bit) ===\n";
for (let r of [0, 128, 255]) {
    for (let g of [0, 128, 255]) {
        for (let b of [0, 128, 255]) {
            out += `${esc(`48;2;${r};${g};${b}`)} ${r},${g},${b} ${reset}`;
        }
        out += "\n";
    }
    out += "\n";
}

// --- Final reset ---
out += "\n=== END ===\n";
out += reset;

writeFileSync("testAsciiCode.txt", out);
console.log("Fichier testAsciiCode.txt créé nyan ≧◡≦");
