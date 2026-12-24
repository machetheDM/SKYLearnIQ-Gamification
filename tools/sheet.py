import sys,glob
from PIL import Image,ImageDraw
out,cols,w=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]); fs=sys.argv[4:]
im=[Image.open(f).convert('RGB') for f in fs]; h=int(im[0].height*w/im[0].width); rows=-(-len(im)//cols)
s=Image.new('RGB',(cols*(w+6),rows*(h+6)),'#444')
for i,x in enumerate(im): s.paste(x.resize((w,h),Image.LANCZOS),((i%cols)*(w+6),(i//cols)*(h+6)))
s.save(out)
