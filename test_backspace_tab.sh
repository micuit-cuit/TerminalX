#!/bin/bash

echo "=== Test Backspace et Tabulations ==="
echo ""

echo "--- Test Backspace ---"
echo -n "Texte avec erreur123"
sleep 0.5
echo -ne "\b\b\b"  # Supprimer "123"
echo "!"
echo ""

echo "--- Test Tabulations ---"
echo -e "Colonne1\tColonne2\tColonne3"
echo -e "A\tB\tC"
echo -e "1\t2\t3"
echo ""

echo "--- Combinaison Tabs et Couleurs ---"
echo -e "\e[31mRouge\e[0m\t\e[32mVert\e[0m\t\e[34mBleu\e[0m"
echo ""

echo "--- Tabulations imbriquées ---"
echo -e "Niveau 1"
echo -e "\tNiveau 2"
echo -e "\t\tNiveau 3"
echo -e "\t\t\tNiveau 4"
echo ""

echo "--- Test correction dynamique ---"
echo -n "Mot mal écrit: wrnog"
sleep 0.5
echo -ne "\b\b\b\b\b"  # Supprimer "wrnog"
echo -n "wrong"
sleep 0.5
echo -ne "\b\b\b\b\b"  # Supprimer "wrong"
echo "right!"
echo ""

echo "=== Fin du test ==="
