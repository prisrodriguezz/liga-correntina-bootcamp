import type { Equipo, Partido } from '../types'

const TEXTO_POR_JUGAR = 'Por jugar'
const TEXTO_EMPATE = 'Empate'
const PREFIJO_GANADOR = 'Ganador: '

type LadoGanador = 'local' | 'visitante' | null

function buscarNombreEquipo(id: string, equipos: Equipo[]): string {
  const encontrado = equipos.find((equipo) => equipo.id === id)
  return encontrado ? encontrado.nombre : id
}

function obtenerResultado(
  partido: Partido,
  nombreLocal: string,
  nombreVisitante: string,
): { texto: string; ganador: LadoGanador } {
  if (partido.golesLocal === null || partido.golesVisitante === null) {
    return { texto: TEXTO_POR_JUGAR, ganador: null }
  }
  if (partido.golesLocal === partido.golesVisitante) {
    return { texto: TEXTO_EMPATE, ganador: null }
  }
  const lado: LadoGanador = partido.golesLocal > partido.golesVisitante ? 'local' : 'visitante'
  const nombreGanador = lado === 'local' ? nombreLocal : nombreVisitante
  return { texto: `${PREFIJO_GANADOR}${nombreGanador}`, ganador: lado }
}

function NombreEquipo({ nombre, esGanador }: { nombre: string; esGanador: boolean }) {
  return esGanador ? <strong>{nombre}</strong> : <span>{nombre}</span>
}

export function TarjetaPartido({ partido, equipos }: { partido: Partido; equipos: Equipo[] }) {
  const nombreLocal = buscarNombreEquipo(partido.local, equipos)
  const nombreVisitante = buscarNombreEquipo(partido.visitante, equipos)
  const hayMarcador = partido.golesLocal !== null && partido.golesVisitante !== null
  const resultado = obtenerResultado(partido, nombreLocal, nombreVisitante)

  return (
    <article>
      <p>Fecha {partido.fecha}</p>
      <p>
        <NombreEquipo nombre={nombreLocal} esGanador={resultado.ganador === 'local'} />
        {' '}
        {hayMarcador ? <span>{`${partido.golesLocal} - ${partido.golesVisitante}`}</span> : 'vs'}
        {' '}
        <NombreEquipo nombre={nombreVisitante} esGanador={resultado.ganador === 'visitante'} />
      </p>
      <p>{resultado.texto}</p>
    </article>
  )
}
