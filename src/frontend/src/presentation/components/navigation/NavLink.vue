
<script lang="ts">
export default {
  props: {
    to: {
      type: String,
      required: true
    },
    label: {
      type: String,
      required: true
    }
  },
  computed: {
    isActive() {
      return this.$route.path === this.to;
    }
  }
}
</script>

<template>
  <RouterLink
    :to="to"
    :class="{
        'font-semibold': true,
        'text-text-darker underline underline-offset-4 decoration-2 decoration-primary-500': isActive,
        'text-text-dark hover:text-text-darker transition-colors duration-300': !isActive
    }"
  >
    {{ label }}
  </RouterLink>
</template>