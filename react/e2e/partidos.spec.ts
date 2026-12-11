import { expect, test } from '@playwright/test'

test('HU-1 muestra las tarjetas de partidos con ganador, empate y por jugar', async ({ page }) => {
  await page.goto('/')

  const seccion = page.getByRole('region', { name: 'Partidos' })
  await expect(seccion.getByRole('article')).toHaveCount(12)
  await expect(seccion.getByText('Ganador: Camba Cuá FC').first()).toBeVisible()
  await expect(seccion.getByText('Empate').first()).toBeVisible()
  await expect(seccion.getByText('Por jugar').first()).toBeVisible()
})
