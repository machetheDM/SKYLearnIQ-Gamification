"""Finds the pages of past papers that ask about a topic, for study only. Run tools/papers.py "Mathematics" first.

    python3 -I tools/paper-pages.py render                       pictures and rough text of every question paper (a few minutes, once)
    python3 -I tools/paper-pages.py 2 4 out.png [2022 2025]      question 4 of every Paper 2 from 2022 to 2025, side by side
    python3 -I tools/paper-pages.py find "tangent" 2             where a word is: paper, page and line. The text is rough

Most question papers are pictures of pages, so we read them with tesseract. Trust the pictures, not the text. The marking
guidelines have real text: <paper>.txt next to the PDF. Everything stays in $SKYLEARN_WORK, outside the repository.
"""
import glob, os, re, subprocess, sys
from concurrent.futures import ThreadPoolExecutor
from PIL import Image

HOME = os.path.join(os.environ.get("SKYLEARN_WORK", "/tmp/skylearn"), "papers", "mathematics")
PAGES = os.path.join(HOME, "pages")


def render(pdf):
    name = re.sub(r"(nsc|sc|and|exams?|examinations?|papers)-", "", os.path.basename(pdf)[:-len("-english.pdf")])
    out = os.path.join(PAGES, name)
    if os.path.exists(out + "/ocr.txt"):
        return name
    os.makedirs(out, exist_ok=True)
    subprocess.run(["pdftoppm", "-r", "85", "-gray", "-png", pdf, out + "/p"])
    subprocess.run(["pdftoppm", "-r", "170", "-gray", "-png", pdf, out + "/big"])
    lines = []
    for big in sorted(glob.glob(out + "/big-*.png")):
        text = subprocess.run(["tesseract", big, "-"], capture_output=True, text=True, env={**os.environ, "OMP_THREAD_LIMIT": "1"}).stdout
        lines += [f"p{big[-6:-4]}: {l}" for l in text.split("\n")]
        os.remove(big)
    open(out + "/ocr.txt", "w").write("\n".join(lines))
    return name


def papers(paper):
    return [d for d in sorted(os.listdir(PAGES)) if d.endswith(f"paper-{paper}")]


args = sys.argv[1:]
if args[0] == "render":
    pdfs = [p for p in glob.glob(HOME + "/*paper-[12]-english.pdf")]
    with ThreadPoolExecutor(4) as pool:
        print("\n".join(pool.map(render, pdfs)))
elif args[0] == "find":
    for d in papers(args[2]):
        for line in open(f"{PAGES}/{d}/ocr.txt"):
            if re.search(args[1], line, re.I):
                print(d, line.strip()[:150])
else:
    paper, question, out = args[0], int(args[1]), args[2]
    first, last = (int(args[3]), int(args[4])) if len(args) > 4 else (2019, 2099)
    pictures = []
    for d in papers(paper):
        if not first <= int(d[:4]) <= last:
            continue
        lines = open(f"{PAGES}/{d}/ocr.txt").read().split("\n")
        starts = {int(m[1]): re.match(r"p(\d+)", l)[1] for l in lines if (m := re.search(r"QUESTION\s+(\d+)\s*$", re.sub(r"[^\w\s:]", "", l)))}
        if question not in starts:
            print("not found in", d, "(look at the pages)")
            continue
        a, b = int(starts[question]), int(starts.get(question + 1, starts[question]))
        for p in range(a, max(a, b if b > a + 1 else a) + 1):
            f = next((f for f in (f"{PAGES}/{d}/p-{p:02d}.png", f"{PAGES}/{d}/p-{p}.png") if os.path.exists(f)), None)
            if f:
                pictures.append((d, p, Image.open(f)))
    for i in range(0, len(pictures), 3):
        some = pictures[i:i + 3]
        sheet, x = Image.new("L", (sum(p.width - 90 for *_, p in some), max(p.height for *_, p in some) - 90), 255), 0
        for *_, p in some:
            sheet.paste(p.crop((45, 45, p.width - 45, p.height - 45)), (x, 0))
            x += p.width - 90
        name = out[:-4] + f"-{i // 3}.png"
        sheet.save(name)
        print(name, ", ".join(f"{d} page {n}" for d, n, _ in some))
