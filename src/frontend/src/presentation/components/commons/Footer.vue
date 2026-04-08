<script setup lang="ts">
const socialLinks = [
	{ label: 'FB', href: '#' },
	{ label: 'IG', href: '#' },
	{ label: 'TW', href: '#' }
]
const platformLinks = [
	{ label: 'Comment ça marche ?', href: '#' },
	{ label: 'Rechercher un objet', href: '#' },
	{ label: 'Proposer un service', href: '#' },
	{ label: 'Les quartiers actifs', href: '#' }
]
const legalLinks: Array<{ label: string; href?: string; to?: string }> = [
	{ label: 'Contact', href: '#' },
	{ label: 'CGU', to: '/terms' },
	{ label: 'Politique de confidentialité', href: '#' },
	{ label: 'Charte de bonne conduite', href: '#' }
]
</script>

<template>
	<footer class="border-t border-text-disabled/40 bg-white">
		<div class="w-full px-4 pb-8 pt-16 mx-auto max-w-7xl">
			<div class="grid grid-cols-1 gap-10 text-center lg:grid-cols-[1.2fr_1fr_1fr_1fr] lg:gap-12 lg:text-left">
				<section class="space-y-4">
					<h2 class="text-xl font-semibold text-accent-600">
						Main dans <span class="text-primary-600">l'Amiens</span>
					</h2>
					<p class="mx-auto max-w-sm text-sm leading-6 text-text-light lg:mx-0">
						La plateforme collaborative locale soutenue par la ville d'Amiens pour encourager
						l'entraide et le partage.
					</p>
					<ul class="flex justify-center space-x-4 text-sm font-medium text-text-lighter lg:justify-start">
						<li v-for="social in socialLinks" :key="social.label">
							<a :href="social.href" class="transition-colors hover:text-accent-600">{{ social.label }}</a>
						</li>
					</ul>
				</section>

				<section class="space-y-4">
					<h3 class="text-lg font-semibold text-text-darker">Plateforme</h3>
					<ul class="space-y-2 text-sm text-text-light">
						<li v-for="link in platformLinks" :key="link.label">
							<a :href="link.href" class="transition-colors hover:text-accent-600">{{ link.label }}</a>
						</li>
					</ul>
				</section>

				<section class="space-y-4">
					<h3 class="text-lg font-semibold text-text-darker">Légal</h3>
					<ul class="space-y-2 text-sm text-text-light">
						<li v-for="link in legalLinks" :key="link.label">
							<RouterLink v-if="link.href" :to="link.href" class="transition-colors hover:text-accent-600">
								{{ link.label }}
							</RouterLink>
							<a v-else :href="link.href" class="transition-colors hover:text-accent-600">{{ link.label }}</a>
						</li>
					</ul>
				</section>

				<section class="space-y-4">
					<h3 class="text-lg font-semibold text-text-darker">Partenaire</h3>
					<img src="@/assets/images/logo-amiens.svg" alt="Logo Amiens Métropole" class="mx-auto w-62.5 h-auto lg:mx-0" />
				</section>
			</div>

			<section class="mt-10 border-t border-text-disabled/40 pt-8">
				<div class="flex justify-center">
					<p class="text-sm text-text-lighter text-center">
						© 2026 Main dans l'Amiens. Tous droits réservés. Fait avec ❤️ en Picardie.
					</p>
				</div>
			</section>
		</div>
	</footer>
</template>
