import os
from pathlib import Path
from multiprocessing import Pool
import argparse

import cv2
import numpy as np


def convert_raw_to_png(image_info):
    rgb_dir, img_w, img_h = image_data
    WIDTH, HEIGHT = int(img_w), int(img_h)
    raw_dir = Path(rgb_dir) / "Color"
    png_dir = Path(rgb_dir) / "ColorPNG"
    png_dir.mkdir(exist_ok=True)
    color_raw_files = [raw_dir / elem for elem in os.listdir(raw_dir) if elem.endswith(".raw")]
    if len(color_raw_files) > 0:
        for raw_file_path in color_raw_files:
            raw_file = np.fromfile(raw_file_path, dtype=np.uint8).reshape(HEIGHT, WIDTH, 4)
            cv2.imwrite(str(png_dir / raw_file_path.name.replace(".raw", ".png")), raw_file)
        print(f"{rgb_dir} converted")

def convert_parrallel(rgb_dir, img_w, img_h):
    capture_root = Path(rgb_dir)
    project_dir = [capture_root / elem for elem in os.listdir(capture_root) if (capture_root / elem).is_dir()]
    kinect_rgb_dir = []
    for project in project_dir:
        kinect_rgb_dir += [project / elem for elem in os.listdir(project) if "Depth" not in elem]
    print(len(kinect_rgb_dir))
    
    # select rgb_dir where no ColorPNG in rgb_dir
    need_to_convert = []
    for rgb_dir in kinect_rgb_dir:
        if not (rgb_dir / "ColorPNG").exists():
            need_to_convert.append((str(rgb_dir), img_w, img_h))
        elif len(os.listdir(rgb_dir / "ColorPNG")) != len(os.listdir(rgb_dir / "Color")):
            need_to_convert.append((str(rgb_dir), img_w, img_h))
    print(f"need to convert length: {len(need_to_convert)}")
    print(need_to_convert)
    # Use multiprocessing to process directories in parallel
    with Pool(len(need_to_convert)) as p:
        p.map(convert_raw_to_png, need_to_convert)


def check_png(capture_root_str):
    capture_root = Path(capture_root_str)
    project_dir = [capture_root / elem for elem in os.listdir(capture_root) if (capture_root / elem).is_dir()]
    kinect_rgb_dir = []
    for project in project_dir:
        kinect_rgb_dir += [project / elem for elem in os.listdir(project) if "Depth" not in elem]
    
    error_list = ""
    for rgb_dir in kinect_rgb_dir:
        folder_size = len(os.listdir(rgb_dir / "ColorPNG"))
        print(f"{rgb_dir} size: {folder_size}")
        if folder_size < 5:
            error_list += f"{rgb_dir}\n"
            pass
    print(error_list)
    with open("error_list.txt", "w") as f:
        f.write(error_list)
    pass


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("capture_root", help="Path of capture dir like 20231008")
    parser.add_argument("width", help="image width")
    parser.add_argument("height", help="image height")
    args = parser.parse_args()

    convert_parrallel(args.capture_root, args.width, args.height)
    pass