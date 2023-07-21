using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KinectDataCapture
{
    internal class Infomation
    {
        string projectname;
        string basepath1, basepath2;
        string projectpath1, projectpath2;
        public List<ProjectInfos> projectInfos = new List<ProjectInfos>();
        public string ProjectName
        {
            get { return projectname; }
            set { projectname = value; }
        }

        public string BasePath1
        {
            get { return basepath1; }
            set { basepath1 = value; }
        }

        public string BasePath2
        {
            get { return basepath2; }
            set { basepath2 = value; }
        }

        public string ProjectPath1
        {
            get { return projectpath1; }
            set { projectpath1 = value; }
        }

        public string ProjectPath2
        {
            get { return projectpath2; }
            set { projectpath2 = value; }
        }
    }

    internal class ProjectInfos : INotifyPropertyChanged
    {
        bool chosen = true;
        string projectname = string.Empty;
        string colornum = string.Empty;
        string depthnum = string.Empty;
        string datestr = string.Empty;
        //string projectpath1 = string.Empty;
        //string projectpath2 = string.Empty;
        public bool Chosen 
        {
            get { return chosen; }
            set
            {
                chosen = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Chosen"));
            }
        }
        public string ProjectName
        {
            get { return projectname; }
            set
            {
                projectname = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ProjectName"));
            }
        }
        public string ColorNum
        {
            get { return colornum; }
            set
            {
                colornum = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ColorNum"));
            }
        }
        public string DepthNum
        {
            get { return depthnum; }
            set
            {
                depthnum = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("DepthNum"));
            }
        }
        public string DateStr
        {
            get { return datestr; }
            set
            {
                datestr = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("DateStr"));
            }
        }

        //public string ProjectPath2
        //{
        //    get { return projectpath2; }
        //    set
        //    {
        //        projectpath2 = value;
        //        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ProjectPath2"));
        //    }
        //}

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, e);
            }
        }
        public ProjectInfos(bool chosen, string projectname, string colornum, string depthnum, string datestr/*, string projectpath1,string projectpath2*/)
        {
            this.chosen = chosen;
            this.projectname = projectname;
            this.colornum = colornum;
            this.depthnum = depthnum;
            this.datestr = datestr;
            //this.projectpath1 = projectpath1;
            //this.projectpath2 = projectpath2;
        }
    }
}
