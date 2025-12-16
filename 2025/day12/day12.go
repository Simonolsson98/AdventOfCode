package main

import (
	"fmt"
	"os"
	"path/filepath"
	"sort"
	"strconv"
	"strings"
	"time"

	"github.com/simonolsson98/adventofcode/utils"
)

// Point represents a coordinate in the grid or shape
type Point struct {
	r, c int
}

// Shape represents a polyomino with all its valid orientations
type Shape struct {
	id         int
	variations [][]Point // List of point-sets, each sorted in scan order
	area       int
}

// Query represents a single problem instance
type Query struct {
	W, H   int
	counts [6]int
}

var shapes map[int]Shape

func main() {
	inputFile := strings.Split(filepath.Base(os.Args[0]), ".")[0] + "_input"
	input, _ := utils.ReadInput(inputFile)

	start := time.Now()
	result := solve(input)
	elapsed := time.Since(start)
	fmt.Println("Day 11 Solution (Part 1):", result)
	fmt.Printf("Part 1 execution time: %.2fµs\n", float64(elapsed.Nanoseconds())/1000.0)
}

func solve(input string) int {
	lines := strings.Split(strings.ReplaceAll(input, "\r\n", "\n"), "\n")
	shapes = make(map[int]Shape)
	var queries []Query

	for i := 0; i < len(lines); i++ {
		line := strings.TrimSpace(lines[i])
		if line == "" {
			continue
		}

		if strings.Contains(line, "x") && strings.Contains(line, ":") {
			parts := strings.Split(line, ":")
			dims := strings.Split(parts[0], "x")
			w, _ := strconv.Atoi(dims[0])
			h, _ := strconv.Atoi(dims[1])

			countsStr := strings.Fields(parts[1])
			var counts [6]int
			for j, s := range countsStr {
				if j < 6 {
					val, _ := strconv.Atoi(s)
					counts[j] = val
				}
			}
			queries = append(queries, Query{W: w, H: h, counts: counts})

		} else if strings.HasSuffix(line, ":") {
			idStr := strings.TrimSuffix(line, ":")
			id, _ := strconv.Atoi(idStr)
			
			var shapeLines []string
			for j := i + 1; j < len(lines); j++ {
				subLine := strings.TrimSpace(lines[j])
				if subLine == "" || strings.HasSuffix(subLine, ":") || strings.Contains(subLine, "x") {
					break
				}
				shapeLines = append(shapeLines, lines[j])
				i = j 
			}
			parseShape(id, shapeLines)
		}
	}
    possibleCounts := 0
	for _, q := range queries {
		if solveQuery(q) {
            possibleCounts++
		}
	}

    return possibleCounts
}

func solveQuery(q Query) bool {
	totalArea := 0
	for id, count := range q.counts {
		if s, ok := shapes[id]; ok {
			totalArea += count * s.area
		}
	}
	gridArea := q.W * q.H
	if totalArea > gridArea {
		return false
	}

	grid := make([]uint64, q.H)
	return backtrack(grid, q.counts, q.W, q.H, gridArea - totalArea)
}

func backtrack(grid []uint64, counts [6]int, W, H, slack int) bool {
	firstR, firstC := -1, -1
	found := false
	
	for r := 0; r < H; r++ {
		if grid[r] == (1<<uint(W)) - 1 { 
			continue
		}
		for c := 0; c < W; c++ {
			if (grid[r] & (1 << uint(c))) == 0 {
				firstR, firstC = r, c
				found = true
				break
			}
		}
		if found {
			break
		}
	}

	if !found {
		return true 
	}

	for id := 0; id < 6; id++ {
		if counts[id] > 0 {
			s := shapes[id]
			for _, pts := range s.variations {
				pt := pts[0]
				startR := firstR - pt.r
				startC := firstC - pt.c
				
				if canPlace(grid, pts, startR, startC, W, H) {
					place(grid, pts, startR, startC)
					counts[id]--
					
					if backtrack(grid, counts, W, H, slack) {
						return true
					}
					
					counts[id]++
					remove(grid, pts, startR, startC)
				}
			}
		}
	}

	if slack > 0 {
		grid[firstR] |= (1 << uint(firstC))
		if backtrack(grid, counts, W, H, slack-1) {
			return true
		}
		grid[firstR] &= ^(1 << uint(firstC))
	}

	return false
}

func parseShape(id int, lines []string) {
	var basePoints []Point
	for r, line := range lines {
		for c, char := range line {
			if char == '#' {
				basePoints = append(basePoints, Point{r, c})
			}
		}
	}

	s := Shape{id: id, area: len(basePoints)}
	uniqueVars := make(map[string][]Point)

	current := basePoints
	for i := 0; i < 2; i++ { 
		for j := 0; j < 4; j++ { 
			normalized := normalize(current)
			key := pointsKey(normalized)
			uniqueVars[key] = normalized
			current = rotate(current)
		}
		current = flip(basePoints)
		basePoints = current 
	}

	for _, v := range uniqueVars {
		s.variations = append(s.variations, v)
	}
	shapes[id] = s
}

func rotate(points []Point) []Point {
	res := make([]Point, len(points))
	for i, p := range points {
		res[i] = Point{p.c, -p.r}
	}
	return res
}

func flip(points []Point) []Point {
	res := make([]Point, len(points))
	for i, p := range points {
		res[i] = Point{p.r, -p.c}
	}
	return res
}

func normalize(points []Point) []Point {
	if len(points) == 0 {
		return nil
	}
	minR, minC := 10000, 10000
	for _, p := range points {
		if p.r < minR { minR = p.r }
		if p.c < minC { minC = p.c }
	}
	
	res := make([]Point, len(points))
	for i, p := range points {
		res[i] = Point{p.r - minR, p.c - minC}
	}

	sort.Slice(res, func(i, j int) bool {
		if res[i].r == res[j].r {
			return res[i].c < res[j].c
		}
		return res[i].r < res[j].r
	})
	return res
}

func pointsKey(points []Point) string {
	var sb strings.Builder
	for _, p := range points {
		sb.WriteString(fmt.Sprintf("%d,%d|", p.r, p.c))
	}
	return sb.String()
}

func canPlace(grid []uint64, points []Point, r, c, W, H int) bool {
	for _, p := range points {
		pr, pc := r+p.r, c+p.c
		if pr < 0 || pr >= H || pc < 0 || pc >= W {
			return false
		}
		if (grid[pr] & (1 << uint(pc))) != 0 {
			return false
		}
	}
	return true
}

func place(grid []uint64, points []Point, r, c int) {
	for _, p := range points {
		grid[r+p.r] |= (1 << uint(c+p.c))
	}
}

func remove(grid []uint64, points []Point, r, c int) {
	for _, p := range points {
		grid[r+p.r] &= ^(1 << uint(c+p.c))
	}
}
