package com.kairo.ecosdoki;

import android.app.Activity;
import android.os.Bundle;
import android.view.MotionEvent;
import android.view.Window;
import android.view.WindowManager;
import android.opengl.GLSurfaceView;

/** Entrada Android nativa do KAIRO. Não depende de Unity, navegador ou licença externa. */
public final class MainActivity extends Activity {
    private GLSurfaceView surface;
    private KairoRenderer renderer;
    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        requestWindowFeature(Window.FEATURE_NO_TITLE);
        getWindow().setFlags(WindowManager.LayoutParams.FLAG_FULLSCREEN, WindowManager.LayoutParams.FLAG_FULLSCREEN);
        getWindow().getDecorView().setSystemUiVisibility(5894 | 1024 | 512 | 4096);
        surface = new GLSurfaceView(this);
        surface.setEGLContextClientVersion(2);
        renderer = new KairoRenderer(this);
        surface.setRenderer(renderer);
        surface.setRenderMode(GLSurfaceView.RENDERMODE_CONTINUOUSLY);
        surface.setOnTouchListener((view, event) -> renderer.handleTouch(event, view.getWidth(), view.getHeight()));
        setContentView(surface);
    }
    @Override protected void onPause() { super.onPause(); if (surface != null) surface.onPause(); }
    @Override protected void onResume() { super.onResume(); if (surface != null) surface.onResume(); }
}
