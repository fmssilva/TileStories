# Joins review/1..6.md (each reviewer's sub-domain) into ontology.md, after the header
import glob
head=open('ontology_head.md',encoding='utf-8').read() if __import__('os').path.exists('ontology_head.md') else ''
body=''.join(open(f'review/{n}.md',encoding='utf-8').read().rstrip()+'\n\n' for n in range(1,7))
open('ontology.md','w',encoding='utf-8').write(head+body)
