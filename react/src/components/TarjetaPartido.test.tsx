import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import type { Equipo, Partido } from '../types'
import { TarjetaPartido } from './TarjetaPartido'

const EQUIPOS: Equipo[] = [
  { id: 'camba-cua', nombre: 'Camba Cuá FC' },
  { id: 'river', nombre: 'River Plate' },
]

describe('TarjetaPartido', () => {
  it('CA-1 muestra fecha, nombres, goles y ganador cuando hay ganador', () => {
    const partido: Partido = {
      id: 1,
      fecha: 1,
      local: 'camba-cua',
      visitante: 'river',
      golesLocal: 2,
      golesVisitante: 1,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    expect(screen.getByRole('article')).toBeInTheDocument()
    expect(screen.getByText('Fecha 1')).toBeInTheDocument()
    expect(screen.getByText('Camba Cuá FC')).toBeInTheDocument()
    expect(screen.getByText('River Plate')).toBeInTheDocument()
    expect(screen.getByText('2 - 1')).toBeInTheDocument()
    expect(screen.getByText('Ganador: Camba Cuá FC')).toBeInTheDocument()
  })

  it('CA-2 muestra Empate cuando los goles son iguales', () => {
    const partido: Partido = {
      id: 2,
      fecha: 1,
      local: 'camba-cua',
      visitante: 'river',
      golesLocal: 1,
      golesVisitante: 1,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    expect(screen.getByText('1 - 1')).toBeInTheDocument()
    expect(screen.getByText('Empate')).toBeInTheDocument()
  })

  it('CA-3 muestra Por jugar sin ganador ni empate cuando hay goles en null', () => {
    const partido: Partido = {
      id: 3,
      fecha: 3,
      local: 'camba-cua',
      visitante: 'river',
      golesLocal: null,
      golesVisitante: null,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    expect(screen.getByText('Por jugar')).toBeInTheDocument()
    expect(screen.queryByText(/Ganador:/)).not.toBeInTheDocument()
    expect(screen.queryByText('Empate')).not.toBeInTheDocument()
  })

  it('CA-4 usa el ID como nombre cuando el equipo no esta en equipos', () => {
    const partido: Partido = {
      id: 4,
      fecha: 2,
      local: 'desconocido',
      visitante: 'river',
      golesLocal: 0,
      golesVisitante: 2,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    expect(screen.getByText('desconocido')).toBeInTheDocument()
    expect(screen.getByText('Ganador: River Plate')).toBeInTheDocument()
  })
})
