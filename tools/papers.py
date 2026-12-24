"""Downloads the national NSC papers and marking guidelines of a subject, with their text, for study only.

    python3 -I tools/papers.py "Mathematics" [first year]

They are copyright of the Department of Basic Education: keep them out of the repository and never copy their words,
diagrams or values. Files go to $SKYLEARN_WORK/papers/<subject>/ (/tmp/skylearn by default), with an index.txt.
"""
import html, os, re, subprocess, sys, urllib.parse as U
from concurrent.futures import ThreadPoolExecutor

SITE = "https://www.education.gov.za"
LIST = SITE + "/Curriculum/NationalSeniorCertificate(NSC)Examinations/NSCPastExaminationpapers.aspx"
subject = sys.argv[1]
first = int(sys.argv[2]) if len(sys.argv) > 2 else 2019
out = os.path.join(os.environ.get("SKYLEARN_WORK", "/tmp/skylearn"), "papers", re.sub(r"\W+", "-", subject.lower()))
os.makedirs(out, exist_ok=True)


def fetch(url, tries="2"):
    return subprocess.run(["curl", "-sL", "-m", "90", "--retry", tries, url.replace(" ", "%20")], capture_output=True).stdout


def text(s):
    return re.sub(r"\s+", " ", re.sub(r"<.*?>", " ", html.unescape(s))).strip()


def sessions():
    page = fetch(LIST).decode("utf8", "replace")
    found = {}
    for href, name in re.findall(r'<a [^>]*href="([^"]+)"[^>]*>(.*?)</a>', page, re.S):
        name, href = text(name), html.unescape(href)
        year = re.search(r"20[12]\d", name)
        if not year or int(year[0]) < first or not re.search("exam|paper", name, re.I) or re.search("Grade 1[01]", name):
            continue
        link = re.search(r"link=([^&]+)", href)
        url = (U.unquote(link[1]).strip() if link else U.urljoin(SITE, href)).rstrip("+ ")
        found[SITE + "/Default.aspx?tabid=" + url if url.isdigit() else url] = name
    return found


def documents(session):
    url, name = session
    page, docs = fetch(url).decode("utf8", "replace"), []
    for part in re.split(r'(?=<span id="[^"]*titleLabel")', page)[1:]:
        if text(part.split("</span>")[0]).lower() != subject.lower():
            continue
        for href, title in re.findall(r'<a [^>]*href="([^"]*(?:LinkClick|\.pdf)[^"]*)"[^>]*>(.*?)</a>', part, re.S):
            title = text(title)
            if title and title != "Download" and ("Afrikaans" not in title or "English" in title):   # marking guidelines are bilingual
                docs.append((name, title, U.urljoin(SITE, html.unescape(href))))
    return docs


def save(doc):
    name, title, url = doc
    file = re.sub(r"\W+", "-", f"{name} {title}").strip("-").lower()
    path = os.path.join(out, file + ".pdf")
    if not os.path.exists(path):
        data = fetch(url)
        if data[:4] != b"%PDF":
            return f"NOT A PDF  {name} | {title} | {url}"
        with open(path, "wb") as f:
            f.write(data)
    subprocess.run(["pdftotext", "-layout", path, path[:-4] + ".txt"])
    return f"{file}.pdf | {name} | {title} | {url}"


with ThreadPoolExecutor(6) as pool:
    docs = [d for group in pool.map(documents, sessions().items()) for d in group]
    lines = sorted(pool.map(save, docs))
with open(os.path.join(out, "index.txt"), "w") as f:
    f.write("\n".join(lines) + "\n")
print("\n".join(lines))
print(len(lines), "documents in", out)
