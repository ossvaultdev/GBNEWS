// The finished program opens no console on Windows.
#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

use std::time::{Duration, Instant};

use app::{APP_NAME, FocusTimer, Phase, clock};
use eframe::egui;

struct MainWindow {
    timer: FocusTimer,
    last: Instant,
}

impl eframe::App for MainWindow {
    fn ui(&mut self, ui: &mut egui::Ui, _frame: &mut eframe::Frame) {
        let now = Instant::now();
        if self.timer.advance(now - self.last).is_some() {
            // The icon of the program blinks, even when its window is behind the others.
            let attention = egui::UserAttentionType::Informational;
            ui.ctx()
                .send_viewport_cmd(egui::ViewportCommand::RequestUserAttention(attention));
        }
        self.last = now;
        if self.timer.running {
            ui.ctx().request_repaint_after(Duration::from_millis(200));
        }

        egui::CentralPanel::default().show(ui, |ui| {
            ui.vertical_centered(|ui| {
                ui.add_space(16.0);
                ui.heading(self.timer.phase().title());
                ui.label(egui::RichText::new(clock(self.timer.remaining())).size(72.0));
                let color = match self.timer.phase() {
                    Phase::Work => egui::Color32::from_rgb(178, 58, 46),
                    Phase::Break => egui::Color32::from_rgb(32, 105, 57),
                };
                ui.add(egui::ProgressBar::new(self.timer.progress()).fill(color));
                ui.add_space(16.0);
                let action = if self.timer.running { "Pause" } else { "Start" };
                if ui
                    .add_sized([140.0, 36.0], egui::Button::new(action))
                    .clicked()
                {
                    self.timer.running = !self.timer.running;
                }
                ui.add_space(8.0);
                ui.columns(2, |columns| {
                    columns[0].vertical_centered_justified(|ui| {
                        if ui.button("Reset").clicked() {
                            self.timer.reset();
                        }
                    });
                    columns[1].vertical_centered_justified(|ui| {
                        if ui.button("Next").clicked() {
                            self.timer.next_phase();
                        }
                    });
                });
                ui.add_space(16.0);
                ui.add(
                    egui::Slider::new(&mut self.timer.work_minutes, 1..=90).text("minutes of work"),
                );
                ui.add(
                    egui::Slider::new(&mut self.timer.break_minutes, 1..=30)
                        .text("minutes of break"),
                );
                ui.add_space(8.0);
                ui.label(format!("Work periods done: {}", self.timer.finished()));
            });
        });
    }
}

/// DirectX on Windows: with OpenGL or Vulkan, some graphics drivers block the window.
fn graphics() -> eframe::egui_wgpu::WgpuConfiguration {
    #[allow(unused_mut)]
    let mut graphics = eframe::egui_wgpu::WgpuConfiguration::default();
    #[cfg(windows)]
    if let eframe::egui_wgpu::WgpuSetup::CreateNew(setup) = &mut graphics.wgpu_setup {
        setup.instance_descriptor.backends = eframe::wgpu::Backends::DX12;
    }
    graphics
}

fn main() -> eframe::Result {
    let options = eframe::NativeOptions {
        viewport: egui::ViewportBuilder::default().with_inner_size([380.0, 400.0]),
        wgpu_options: graphics(),
        ..Default::default()
    };
    eframe::run_native(
        APP_NAME,
        options,
        Box::new(|_| {
            Ok(Box::new(MainWindow {
                timer: FocusTimer::default(),
                last: Instant::now(),
            }))
        }),
    )
}
