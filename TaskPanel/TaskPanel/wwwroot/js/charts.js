/**
 * Initializes a chart on a <canvas> element.
 *
 * @param {string} canvasId - The ID of the <canvas> element where the chart will be rendered.
 * @param {object} chartConfig - The configuration object for the chart, including data and options.
 */
function renderEffort(investedTime, estimatedEffort) {
    const remainingEffort = Math.max(estimatedEffort - investedTime, 0);
    const allEfforts = investedTime + remainingEffort;
    var ctx = document.getElementById('effortChart').getContext('2d');
    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Total Efforts','Invested Time', 'Remaining Effort'],
            datasets: [{
                data: [allEfforts,investedTime, remainingEffort],
                backgroundColor: ['#1052cd', '#ce10e5', '#4CAF50']
            }]
        },
        options: {
            events: [],
            plugins: {
                tooltip: { enabled: true }
            }
        }
    });
}

function renderTasks(panelTasks) {
    // Extract labels and data from the panelTasks array
    const labels = panelTasks.map(task => task.title); // Titles of the tasks
    const estimatedTimes = panelTasks.map(task => task.estimateTime); // Estimated times
    const realTimes = panelTasks.map(task => task.realTime); // Real times
    
    

    var ctx = document.getElementById('tasksChart').getContext('2d');
    
    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels, // Titles as labels for the X-axis
            datasets: [
                {
                    label: 'Estimated Time', // Label for the estimated time dataset
                    data: estimatedTimes, // Data for estimated time
                    backgroundColor: '#1052cd', // Blue color
                    borderColor: '#1052cd',
                    borderWidth: 1
                },
                {
                    label: 'Real Time', // Label for the real time dataset
                    data: realTimes, // Data for real time
                    backgroundColor: '#ce10e5', // Purple color
                    borderColor: '#ce10e5',
                    borderWidth: 1
                }
            ]
        },
        options: {
            responsive: true,
            plugins: {
                legend: {
                    position: 'top' // Legend position
                },
                tooltip: {
                    enabled: true // Enable tooltips
                },
                title: {
                    display: true,
                    text: 'Task Effort Analysis' // Title of the chart
                }
            },
            scales: {
                x: {
                    title: {
                        display: true,
                        text: 'Tasks' // X-axis title
                    }
                },
                y: {
                    beginAtZero: true, // Start Y-axis at zero
                    title: {
                        display: true,
                        text: 'Time (hours)' // Y-axis title
                    }
                }
            }
        }
    });
}

function renderTasksPerformance(panelTasks) {
    const finishedTasks = panelTasks.filter(task => task.finished);
    let overestimatedCount = 0;
    let exactCount = 0;
    let underestimatedCount = 0;
    finishedTasks.forEach(task => {
        if (task.realTime > task.estimateTime) {
            underestimatedCount++;
        } else if (task.realTime === task.estimateTime) {
            exactCount++;
        } else if (task.realTime < task.estimateTime) {
            overestimatedCount++;
        }
    });

    var ctx = document.getElementById('performanceChart').getContext('2d');

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Effort Types'], // Etiquetas en el eje X
            datasets: [
                {
                    label: 'OverEstimated Effort',
                    data: [overestimatedCount], 
                    backgroundColor: '#1052cd',
                    borderColor: '#1052cd',
                    borderWidth: 1
                },
                {
                    label: 'UnderEstimated Effort',
                    data: [underestimatedCount], 
                    backgroundColor: '#ce10e5',
                    borderColor: '#ce10e5',
                    borderWidth: 1
                },
                {
                    label: 'Accurate Effort',
                    data: [exactCount], 
                    backgroundColor: '#4CAF50',
                    borderColor: '#4CAF50',
                    borderWidth: 1
                }
            ]
        },
        options: {
            responsive: true,
            plugins: {
                legend: {
                    position: 'top'
                },
                tooltip: {
                    enabled: true
                },
                title: {
                    display: true,
                    text: 'Task Effort Analysis'
                }
            },
            scales: {
                x: {
                    title: {
                        display: true,
                        text: 'Tasks'
                    }
                },
                y: {
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: 'Count'
                    }
                }
            }
        }
    });new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Effort Types'], // Etiquetas en el eje X
            datasets: [
                {
                    label: 'OverEstimated Effort',
                    data: [overestimatedCount], // Dato dentro de un array
                    backgroundColor: '#1052cd',
                    borderColor: '#1052cd',
                    borderWidth: 1
                },
                {
                    label: 'UnderEstimated Effort',
                    data: [underestimatedCount], // Dato dentro de un array
                    backgroundColor: '#ce10e5',
                    borderColor: '#ce10e5',
                    borderWidth: 1
                },
                {
                    label: 'Accurate Effort',
                    data: [exactCount], // Dato dentro de un array
                    backgroundColor: '#4CAF50',
                    borderColor: '#4CAF50',
                    borderWidth: 1
                }
            ]
        },
        options: {
            responsive: true,
            plugins: {
                legend: {
                    position: 'top'
                },
                tooltip: {
                    enabled: true
                },
                title: {
                    display: true,
                    text: 'Task Effort Analysis'
                }
            },
            scales: {
                x: {
                    title: {
                        display: true,
                        text: 'Tasks'
                    }
                },
                y: {
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: 'Count'
                    }
                }
            }
        }
    });
}
