'''
Flashbackup

____________________________
Dieser Code basiert dem Projekt "flashbackup" von klaxxon
https://github.com/klaxxon/FlashBackup und ist unter der MIT Lizenz veröffentlicht.

Im Folgenden ist der unter dem Link verfügbare Code restrukturiert und auf den 
Use-Case angepasst worden.
____________________________

Simple, database backed backup utility with compression

Usage: python flashbackup.py [fromdir1 fromdir2 ...] todir

Example: Need to backup subversion and Arduino directory.  Flash drive is mounted at /media/flash

$>python flashbackup.py /var/subversion /home/jgettys/Arduino /media/flash

The flash drive will have a backup directory containing the full paths of both the /var/subversion and /home/jgettys/Arduino backups.
All files will be bzip2 and have a bz2 extension.

'''

import sys
import os
import bz2
from time import gmtime, strftime, localtime


def humanize_bytes(bytes, precision=2):
    abbrevs = (
        (1 << 50, 'PB'),
        (1 << 40, 'TB'),
        (1 << 30, 'GB'),
        (1 << 20, 'MB'),
        (1 << 10, 'kB'),
        (1, 'bytes')
    )
    if bytes == 1:
        return '1 byte'
    for factor, suffix in abbrevs:
        if bytes >= factor:
            break
    if factor == 1:
        precision = 0
    return '%.*f %s' % (precision, 1.0 * bytes / factor, suffix)

def copyfile(fname, toname):

    # showing stat information of file "fname"
    st = os.stat(fname)
    fsrc = open(fname, "rb")

    # file destination + specification of file nomenclature
    fdst = bz2.BZ2File(toname + ".bz2", "wb", compresslevel=9)

    hsz = humanize_bytes(st.st_size)
    sys.stdout.write("%12d / %-12s\r" % (0, hsz))
    copied = 0
    lastperc = 0
    while True:
        buf = fsrc.read(65536)
        if not buf:
            break
        fdst.write(buf)
        copied += len(buf)
        perc = int(100 * copied / st.st_size)
        if (perc == lastperc):
            continue
        lastperc = perc
        sys.stdout.write("%12s / %-12s : " % (humanize_bytes(copied), hsz))
        i = 0
        while (i < perc):
            sys.stdout.write("*")
            i = i + 2
        while (i < 100):
            sys.stdout.write("-")
            i = i + 2
        sys.stdout.write(" %d%%\r" % (perc))
        sys.stdout.flush()
    fsrc.close()
    sys.stdout.write("\nsyncing....")
    # os.sync();
    fdst.close()
    sys.stdout.write("\n\n")


def copyFile(fromname, todir):
    path = os.path.dirname(fromname)
    file = os.path.basename(fromname)
    #timestamp = strftime("%Y-%m-%d_%H-%M-%S", localtime())
    timestamp = strftime("%Y-%m-%d_%H-%M",localtime())
    topath = todir + "/backup_"+ timestamp + "/"
    # Create full path if it does not exist
    if not os.path.exists(topath):
        os.makedirs(topath)

    copyfile(fromname, topath + "/" + file)


def dobackup(dirfrom, dirto):
    global filecount, copycount, filetotal
    # Walk through directories
    for dirName, subdirList, fileList in os.walk(dirfrom):
        for fname in fileList:
            filecount = filecount + 1
            fname = dirName + "/" + fname
            copyFile(fname, dirto)

def usage():
    print('Usage: flashbackup.py [fromdir1 fromdir2...] todir')
    sys.exit(' ')


def main():
    global filecount, copycount, filetotal
    filecount = 0
    copycount = 0
    if len(sys.argv) < 3:
        usage()
    dirto = sys.argv[len(sys.argv) - 1]
    for i in range(1, len(sys.argv) - 1):
        dirfrom = sys.argv[i]
        dobackup(dirfrom, dirto)
    sys.exit(' ')

# -------------------------------
if __name__ == "__main__":
    main()

