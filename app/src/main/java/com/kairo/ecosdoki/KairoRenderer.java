package com.kairo.ecosdoki;

import android.content.Context;
import android.opengl.GLES20;
import android.opengl.GLSurfaceView;
import android.opengl.Matrix;
import android.view.MotionEvent;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.nio.FloatBuffer;
import javax.microedition.khronos.egl.EGLConfig;
import javax.microedition.khronos.opengles.GL10;

/** Cena 3D inicial em OpenGL ES 2.0: vale, árvores, personagem, alvo e controles touch. */
public final class KairoRenderer implements GLSurfaceView.Renderer {
    private static final String VS = "attribute vec3 aPos; uniform mat4 uMvp; void main(){ gl_Position=uMvp*vec4(aPos,1.0); }";
    private static final String FS = "precision mediump float; uniform vec4 uColor; void main(){ gl_FragColor=uColor; }";
    private final Context context;
    private int program, pos, mvp, color;
    private final float[] projection=new float[16], view=new float[16], model=new float[16], vp=new float[16], out=new float[16];
    private float playerX=0f, playerZ=0f, yaw=0f, pitch=0f, lastX, lastY;
    private boolean dragging=false;
    private long lastAttack=0;
    private FloatBuffer cube;
    public KairoRenderer(Context c){context=c; cube=buffer(new float[]{
        -1,-1,-1, 1,-1,-1, 1,1,-1, -1,-1,-1, 1,1,-1, -1,1,-1,
        -1,-1,1, 1,1,1, 1,-1,1, -1,-1,1, -1,1,1, 1,1,1,
        -1,-1,-1, -1,1,-1, -1,1,1, -1,-1,-1, -1,1,1, -1,-1,1,
        1,-1,-1, 1,-1,1, 1,1,1, 1,-1,-1, 1,1,1, 1,1,-1,
        -1,1,-1, -1,1,1, 1,1,1, -1,1,-1, 1,1,1, 1,1,-1,
        -1,-1,-1, 1,-1,1, -1,-1,1, -1,-1,-1, 1,-1,-1, 1,-1,1});}
    private static FloatBuffer buffer(float[] a){FloatBuffer b=ByteBuffer.allocateDirect(a.length*4).order(ByteOrder.nativeOrder()).asFloatBuffer();b.put(a).position(0);return b;}
    @Override public void onSurfaceCreated(GL10 gl,EGLConfig cfg){GLES20.glClearColor(.48f,.72f,.88f,1);GLES20.glEnable(GLES20.GL_DEPTH_TEST);program=GLES20.glCreateProgram();int v=shader(GLES20.GL_VERTEX_SHADER,VS),f=shader(GLES20.GL_FRAGMENT_SHADER,FS);GLES20.glAttachShader(program,v);GLES20.glAttachShader(program,f);GLES20.glLinkProgram(program);pos=GLES20.glGetAttribLocation(program,"aPos");mvp=GLES20.glGetUniformLocation(program,"uMvp");color=GLES20.glGetUniformLocation(program,"uColor");}
    private int shader(int type,String src){int s=GLES20.glCreateShader(type);GLES20.glShaderSource(s,src);GLES20.glCompileShader(s);return s;}
    @Override public void onSurfaceChanged(GL10 gl,int w,int h){GLES20.glViewport(0,0,w,h);Matrix.perspectiveM(projection,0,58f,(float)w/Math.max(1,h),.1f,100f);}
    @Override public void onDrawFrame(GL10 gl){GLES20.glClear(GLES20.GL_COLOR_BUFFER_BIT|GLES20.GL_DEPTH_BUFFER_BIT);GLES20.glUseProgram(program);Matrix.setLookAtM(view,0,playerX+5f*(float)Math.sin(yaw),4.0f,playerZ+7f*(float)Math.cos(yaw),playerX,1f,playerZ,0,1,0);Matrix.multiplyMM(vp,0,projection,0,view,0);
        draw(0,-1.0f,0,22,0.25f,22,.24f,.48f,.30f); // chão verde
        draw(0,-.45f,-8,4,.8f,1,.15f,.55f,.68f); // água distante
        for(int i=0;i<12;i++){float x=(i%4-1.5f)*4.4f;float z=-((i/4)*5+3);draw(x,1,z,.42f,2,.42f,.32f,.18f,.10f);draw(x,3.1f,z,1.55f,1.55f,1.55f,.12f,.48f,.28f);}
        draw(0,.45f,-5,1.1f,.65f,.75f,.95f,.67f,.20f); // pedra de ki
        draw(playerX,0.45f,playerZ,.42f,.85f,.32f,.18f,.35f,.95f);draw(playerX,1.45f,playerZ,.28f,.28f,.28f,.96f,.78f,.65f);
        float pulse=(float)(1.0+0.08*Math.sin(System.nanoTime()/180000000.0));draw(0,.65f,-8,1.0f*pulse,.8f*pulse,1.0f*pulse,.9f,.2f,.2f);
    }
    private void draw(float x,float y,float z,float sx,float sy,float sz,float r,float g,float b){Matrix.setIdentityM(model,0);Matrix.translateM(model,0,x,y,z);Matrix.scaleM(model,0,sx,sy,sz);Matrix.multiplyMM(out,0,vp,0,model,0);GLES20.glUniformMatrix4fv(mvp,1,false,out,0);GLES20.glUniform4f(color,r,g,b,1);GLES20.glEnableVertexAttribArray(pos);GLES20.glVertexAttribPointer(pos,3,GLES20.GL_FLOAT,false,0,cube);GLES20.glDrawArrays(GLES20.GL_TRIANGLES,0,36);GLES20.glDisableVertexAttribArray(pos);}
    public boolean handleTouch(MotionEvent e,int width,int height){float x=e.getX(),y=e.getY();if(e.getAction()==MotionEvent.ACTION_DOWN){lastX=x;lastY=y;dragging=true;return true;}if(e.getAction()==MotionEvent.ACTION_MOVE&&dragging){float dx=x-lastX,dy=y-lastY;if(x>width*.42f){yaw+=dx*.006f;pitch=Math.max(-.3f,Math.min(.6f,pitch+dy*.003f));}else{playerX+=dx*.012f;playerZ+=dy*.012f;}lastX=x;lastY=y;return true;}if(e.getAction()==MotionEvent.ACTION_UP){dragging=false;if(x>width*.78f&&y>height*.62f)lastAttack=System.currentTimeMillis();return true;}return true;}
}
