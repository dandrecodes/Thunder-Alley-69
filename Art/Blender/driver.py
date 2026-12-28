"""Build the stock MakeHuman cast with the steering and seating poses."""
from people import *

clear()
pilot=Pose('caucasian-male-young',driving=True)
build(pilot,'short02','male_casualsuit06')
export('Driver')

from spectators import spectators
spectators()

from visitors import visitors
visitors()
