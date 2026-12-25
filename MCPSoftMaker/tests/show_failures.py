"""Shows the failed tests of a .trx file on the page of the GitHub Actions run."""
import glob
import sys
import xml.etree.ElementTree as tree

SPACE = "{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}"
for path in glob.glob(sys.argv[1], recursive=True):
    for result in tree.parse(path).iter(SPACE + "UnitTestResult"):
        if result.get("outcome") == "Failed":
            text = "\n".join((result.findtext(f".//{SPACE}{name}") or "")[-3000:] for name in ("Message", "StackTrace"))
            # GitHub reads one line, and shows ten errors for each step.
            print(f"::error title={result.get('testName')[:120]}::" + text.replace("%", "%25").replace("\r", "").replace("\n", "%0A"))
