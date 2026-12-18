# Splits ontology_skeleton.md into one file per sub-domain (review/<n>.md) for the reviewers; merge_review.py joins them back
import re
s=open('ontology_skeleton.md',encoding='utf-8').read()
parts=re.split(r'(?m)^(# .+)$',s)
n=0
for i in range(1,len(parts),2):
    n+=1
    open(f'review/{n}.md','w',encoding='utf-8').write(parts[i]+parts[i+1])
    print(n,parts[i],parts[i+1].count('Verdict:'))
