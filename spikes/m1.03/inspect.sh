#!/usr/bin/env bash
set -euo pipefail

cd /output
export LC_ALL=C.UTF-8
pdfinfo -v
pdfinfo recipe.pdf | tee info.txt
grep -Eq '^Pages:[[:space:]]+1$' info.txt
grep -Eq '^Page size:.*\(A4\)' info.txt

pdffonts recipe.pdf | tee fonts.txt
awk 'NR > 2 {
  if ($(NF-4) != "yes" || $(NF-3) != "yes" || $(NF-2) != "yes") exit 1
  if ($1 ~ /^[A-Z]+\+Inter/) inter++
  else if ($1 ~ /^[A-Z]+\+Lora/) lora++
  else exit 1
} END { if (!inter || !lora) exit 1 }' fonts.txt

pdftotext -enc UTF-8 recipe.pdf recipe.txt
grep -Fx 'Æblegrød med blåbær og fløde' recipe.txt
grep -Fx '4 portioner · 25 minutter' recipe.txt
grep -Fx 'INGREDIENSER' recipe.txt
grep -Fx '4 æbler' recipe.txt
grep -Fx '100 g blåbær' recipe.txt
grep -Fx '1,5 dl fløde' recipe.txt
grep -Fx 'SÅDAN GØR DU' recipe.txt
grep -Fx '1. Skær æblerne i både, og kog dem møre med lidt vand.' recipe.txt
grep -Fx '2. Rør blåbærrene i, og lad grøden køle af.' recipe.txt
grep -Fx '3. Servér grøden med kold fløde.' recipe.txt

pdftoppm -r 120 -png -singlefile recipe.pdf recipe
