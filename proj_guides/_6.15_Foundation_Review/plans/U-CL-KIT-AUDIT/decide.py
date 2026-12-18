# Classifies the after rows: each Unity|mock difference named by its decision (decided.tsv); anything unnamed stays «differs»
import csv
def load():
    out=[]
    for r in csv.reader(open("decided.tsv",encoding="utf-8"),delimiter="\t"):
        if not r or r[0].startswith("#"): continue
        out.append((r[0],r[1].split(","),r[2],r[3]))
    return out
def classify(rows):
    D=load(); res=[]
    for k,lk,st,u,m in rows:
        if st in("differs","unity-missing"):
            for tok,looks,cls,why in D:
                if (tok==k or (tok.endswith("*") and k.startswith(tok[:-1]))) and ("*" in looks or lk in looks):
                    st=cls+" "+why; break
        res.append((k,lk,st,u,m))
    return res
