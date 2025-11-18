import * as d3 from 'd3';

// Small helper to draw a line chart given an element selector and data
export function drawSalesLineChart(selector: string, data: Array<{ date: string; sales: number }>) {
  const container = d3.select(selector);
  if (container.empty()) return;

  const width = 640;
  const height = 320;
  const margin = { top: 20, right: 20, bottom: 30, left: 40 };

  const svg = container.append('svg')
    .attr('width', width)
    .attr('height', height);

  const parse = d3.timeParse('%Y-%m-%d');
  const points = data.map(d => ({ date: parse(d.date) as Date, sales: d.sales }));

  const x = d3.scaleTime()
    .domain(d3.extent(points, d => d.date) as [Date, Date])
    .range([margin.left, width - margin.right]);

  const y = d3.scaleLinear()
    .domain([0, d3.max(points, d => d.sales) ?? 0])
    .nice()
    .range([height - margin.bottom, margin.top]);

  const line = d3.line<any>()
    .x(d => x(d.date))
    .y(d => y(d.sales));

  svg.append('g')
    .attr('transform', `translate(0,${height - margin.bottom})`)
    .call(d3.axisBottom(x).ticks(6));

  svg.append('g')
    .attr('transform', `translate(${margin.left},0)`)
    .call(d3.axisLeft(y));

  svg.append('path')
    .datum(points)
    .attr('fill', 'none')
    .attr('stroke', 'steelblue')
    .attr('stroke-width', 1.5)
    .attr('d', line as any);
}

export default { drawSalesLineChart };
