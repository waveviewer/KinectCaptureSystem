cmake_minimum_required(VERSION 3.15)

project(KinectCalibration)

include_directories(/usr/include/k4a)
link_directories(/usr/lib/x86_64-linux-gnu)

add_executable(KinectCalibration main.cpp)
target_link_libraries(KinectCalibration PRIVATE k4a)