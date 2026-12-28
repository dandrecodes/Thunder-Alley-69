"""Alternate edit of the supplied 150 BPM recording for the two trailer cuts."""
from mix import read, section
from takes import ROOT


def arrange(track, spot):
    song = read(ROOT / "Art" / "Trailer" / "Rebel Yell.mp3")

    def phrase(at, start, duration, gain=0, tail=.018):
        # Crossfade just ahead of the drum transient, without doubling the hit.
        lead = min(.039, start, at)
        section(track, at-lead, song, gain, start-lead, duration+lead-.014,
                attack=.022 if lead else .001, release=tail)

    if spot:
        phrase(0, 0, 5.4)
        phrase(5.4, 11.8, 1.6)
        phrase(7, 13.4, 6.4)
        phrase(13.4, 106.2, 1.78, -.6, .45)
        phrase(16, 80.6, 6.4, .85)
        phrase(22.4, 122.7, 2, .35)
        # One extra beat of the snare roll leads into the title at 26 seconds.
        phrase(24.4, 124.3, 3.114, .35, .19)
        logo = 26
    else:
        # The first two seconds belong to the burnout. Leave the snare pickup intact.
        phrase(2.2, 0, 5.4)
        phrase(7.6, 11.8, 14.4)
        phrase(22, 26.2, 6.4, .4)
        phrase(28.4, 77.4, 3.2, -.7)
        phrase(31.6, 106.2, 1.69, -.9, .44)
        # Green at 34. Leave the riff at its recorded tempo through the sprint.
        phrase(34, 39, 15.2, 1.2)
        phrase(49.2, 80.6, 9.6, .85)
        phrase(58.8, 122.7, 4.714, .35, .19)
        logo = 62

    # Fold the last part of the guitar decay under the original closing drum hit.
    section(track, logo+1.225, song, .1, 129.675, 2.775, attack=.285, release=.12)
