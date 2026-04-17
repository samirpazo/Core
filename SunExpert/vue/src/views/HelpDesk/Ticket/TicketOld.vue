<template>
	<div>
		<v-row>
			<v-col lg="11" md="12" sm="12">
				<s-toolbar
					label="Tickets"
				></s-toolbar>
			</v-col>
			<v-col lg="1" md="12" sm="12">
				<v-btn
					fab
					dark
					color="green"
					small
					@click="openModalCreateTicket()"
				>
					<i class="fas fa-plus"></i>
				</v-btn>
			</v-col>
		</v-row>
		<v-row>
			<v-col>
				<v-data-table
					:headers="headers"
				>

				</v-data-table>
			</v-col>
		</v-row>

		<v-dialog
			v-model="dialogTicket"
			width="500"
			height="300"
		>
			<create-ticket></create-ticket>
		</v-dialog>
	</div>
</template>

<script>
	import CreateTicket from "./CreateTicket"

	export default {
		components: {
			CreateTicket,
		},

		data() {
			return {
				headers: [
					{ text: "ID", value: "ID"}
				],
				dialogTicket : false,
			}
		},

		methods: {
			openModalCreateTicket() {
				this.dialogTicket = true;
			}
		},
	}
</script>

<style scoped>

</style>