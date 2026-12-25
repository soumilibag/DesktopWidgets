from PIL import Image, ImageDraw,ImageFont
import math,random
W,H=320,180
sheet=Image.new('RGB',(1536,342),'#101219')
sd=ImageDraw.Draw(sheet)
def block(x,y,w,h,c):
 if w>0 and h>0:d.rectangle((x+194,y+90,x+193+w,y+89+h),c)
def roundbox(x,y,w,h,r,c):
 block(x+r,y,w-2*r,h,c);block(x,y+r,w,h-2*r,c)
def dot(x,y,c):block(x,y,1,1,c)
def star(x,y,c):
 block(x-2,y,5,1,c);block(x,y-2,1,5,c);dot(x,y,'#ffffff')
def init(tint):
 global im,d
 im=Image.new('RGB',(W,H));d=ImageDraw.Draw(im)
 for y in range(H):
  for x in range(W):
   a=math.exp(-((x-194)/51)**2-((y-90)/49)**2)
   im.putpixel((x,y),tuple(v+int(g*a) for v,g in zip((6,9,16),tint)))
def finish(n,name):
 out=im.resize((3840,2160),Image.Resampling.NEAREST)
 if n<3:
  g=ImageDraw.Draw(out,'RGBA')
  for x in range(0,3840,72):g.line((x,0,x,2160),(110,150,210,13),2)
  for y in range(0,2160,72):g.line((0,y,3840,y),(110,150,210,13),2)
 out.save(name+'.png')
 preview=out.resize((1280,720),Image.Resampling.LANCZOS)
 widgets=Image.open('Mauve-preview.png').convert('RGBA').resize((578,606),Image.Resampling.LANCZOS)
 preview.paste(widgets,(18,12),widgets)
 preview.save('Pocket Moon layout.png')
ice='#e3f5ff';blue='#538bff';aqua='#4aeafa';shade='#2b427d';black='#101732';violet='#9884fc'
init((14,14,47))
for x,y in [(-28,-34),(37,-24),(31,25),(-28,21),(-27,5),(23,-47)]:star(x,y,ice)
roundbox(-23,-39,46,81,4,shade);roundbox(-23,-40,46,78,3,'#82a6f5');roundbox(-23,-40,44,76,3,'#bddaff')
block(-20,-40,37,2,ice)
roundbox(-20,-36,39,41,2,black)
for j in range(33):
 block(-17,-32+j,33,1,['#141742','#22245a','#393573','#6059ab','#9184db','#ffb0ab'][j//6])
for x in range(-7,8):
 for y in range(-7,8):
  if x*x+y*y<46 and (x-3)**2+(y+2)**2>36:dot(5+x,-21+y,'#ffedba')
for x,y in [(-12,-26),(-4,-21),(-7,-13),(11,-29),(13,-16),(-1,-28)]:dot(x,y,'white')
for x in range(-17,16):
 h=int(5+3*math.cos(x*.4)+1.5*math.sin(x*.75))
 block(x,1-h,1,h,'#292652');block(x,-1-int(math.cos(x*.25)*2),1,4,black)
block(-13,10,4,12,black);block(-17,14,12,4,black)
for x,y in [(5,16),(12,11)]:roundbox(x,y,6,6,1,shade);roundbox(x,y-1,6,6,1,'#7752de')
for x in [-7,1]:block(x,28,5,2,shade)
for x in range(10,19,3):block(x,26,1,6,blue)
heart=['.###.###.','#########','#########','#########','.#######.','..#####..','...###...','....#....']
for index,left in enumerate((-17,-5,7)):
 for row,line in enumerate(heart):
  for col,pixel in enumerate(line):
   if pixel=='.':continue
   color=('#ff535f' if row<4 else '#df324e') if index<2 else '#37415c'
   if index<2 and (col,row) in [(2,1),(1,2)]:color='#ffb9b6'
   dot(left+col,-57+row,color)
glyphs={
 'L':'100/100/100/100/111','V':'101/101/101/101/010',
 '.':'0/0/0/0/1','2':'111/001/111/100/111','1':'010/110/010/010/111',
 'X':'101/101/010/101/101','P':'110/101/110/100/100'}
def caption(x,y,text,color):
 for char in text:
  rows=glyphs[char].split('/')
  for j,row in enumerate(rows):
   for i,v in enumerate(row):
    if v=='1':dot(x+i,y+j,color)
  x+=len(rows[0])+1
caption(-29,51,'LV.', '#9baacb')
caption(-19,51,'21',ice)
caption(-8,51,'XP','#9baacb')
for i in range(10):
 x=2+i*3
 block(x,51,2,5,blue if i<7 else '#29324e')
 if i<7:block(x,51,2,1,'#86dbff')
finish(2,'Pocket Moon XP 4K')
