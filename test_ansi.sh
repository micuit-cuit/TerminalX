#!/bin/bash

echo "=== Test Support Codes ANSI ==="
echo ""

echo "--- Styles de texte ---"
echo -e "\e[1mGras (Bold)\e[0m"
echo -e "\e[2mIntensité faible (Dim)\e[0m"
echo -e "\e[3mItalique\e[0m"
echo -e "\e[4mSouligné (Underline)\e[0m"
echo -e "\e[5mClignotant (Blink)\e[0m"
echo -e "\e[7mInverse (Reverse)\e[0m"
echo -e "\e[8mCaché (Hidden) - pas visible\e[0m Normal"
echo -e "\e[9mBarré (Strikethrough)\e[0m"
echo -e "\e[1m\e[4m\e[3mBold + Underline + Italic\e[0m"
echo ""

echo "--- Couleurs de base (30-37) ---"
echo -e "\e[30mNoir\e[0m \e[31mRouge\e[0m \e[32mVert\e[0m \e[33mJaune\e[0m"
echo -e "\e[34mBleu\e[0m \e[35mMagenta\e[0m \e[36mCyan\e[0m \e[37mBlanc\e[0m"
echo ""

echo "--- Couleurs vives (90-97) ---"
echo -e "\e[90mGris foncé\e[0m \e[91mRouge vif\e[0m \e[92mVert vif\e[0m \e[93mJaune vif\e[0m"
echo -e "\e[94mBleu vif\e[0m \e[95mMagenta vif\e[0m \e[96mCyan vif\e[0m \e[97mBlanc vif\e[0m"
echo ""

echo "--- Couleurs de fond (40-47) ---"
echo -e "\e[40m Noir \e[0m \e[41m Rouge \e[0m \e[42m Vert \e[0m \e[43m Jaune \e[0m"
echo -e "\e[44m Bleu \e[0m \e[45m Magenta \e[0m \e[46m Cyan \e[0m \e[47m Blanc \e[0m"
echo ""

echo "--- Couleurs de fond vives (100-107) ---"
echo -e "\e[100m Gris \e[0m \e[101m Rouge vif \e[0m \e[102m Vert vif \e[0m \e[103m Jaune vif \e[0m"
echo -e "\e[104m Bleu vif \e[0m \e[105m Magenta vif \e[0m \e[106m Cyan vif \e[0m \e[107m\e[30m Blanc vif \e[0m"
echo ""

echo "--- Couleurs combinées ---"
echo -e "\e[1;31mRouge gras\e[0m \e[4;32mVert souligné\e[0m \e[7;33mJaune inversé\e[0m"
echo -e "\e[1;4;35mMagenta gras souligné\e[0m"
echo -e "\e[42;31mRouge sur fond vert\e[0m \e[43;34mBleu sur fond jaune\e[0m"
echo ""

echo "--- Couleurs 256 (38;5;n et 48;5;n) ---"
echo -e "\e[38;5;196mRouge pur (256)\e[0m \e[38;5;21mBleu (256)\e[0m \e[38;5;226mJaune (256)\e[0m"
echo -e "\e[48;5;201;38;5;16m Texte noir sur fond rose \e[0m"
echo ""

echo "--- Couleurs RGB (38;2;R;G;B et 48;2;R;G;B) ---"
echo -e "\e[38;2;255;100;0mOrange RGB\e[0m \e[38;2;128;0;128mPourpre RGB\e[0m"
echo -e "\e[48;2;0;100;200;38;2;255;255;255m Blanc sur fond bleu RGB \e[0m"
echo ""

echo "--- Reset des attributs ---"
echo -e "\e[1;4;31mGras souligné rouge\e[21m plus de gras\e[24m plus de soulignement\e[39m couleur par défaut\e[0m"
echo ""

echo "=== Fin du test ==="
