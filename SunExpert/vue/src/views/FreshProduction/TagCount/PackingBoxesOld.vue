<template>	
	<div>
		<v-card
		>
			<v-container>
				<v-row v-for="item in items" >
					<v-col lg="4" >
						<img
							:lazy-src = "image"
							height="400"
							width="350"
							:src="item.photo"
						></img>
					</v-col>
					<v-col lg="4">
						<h1>
							<b>{{item.Cbpbaler}}</b>
						</h1>
					</v-col>
					<v-col lg="4" align="center">
						<!-- <v-card
							color="orange"
							outlined
							height="400"
						>
							<v-card-title>
								<h1>{{ item.CbpBoxNumber }}</h1>
							</v-card-title>
						</v-card> -->
						<div 
							color="orange"
							class="text-h1"
						>
							{{ item.CbpBoxNumber }}
						</div>
						<!-- <v-item
							v-for="[
							c,
							text,
							size,
							weight,
							spacing,
							margin
							] in classes"
							:key="c"
						>
							<template v-slot:default="{ active, toggle }">
								<div
								:class="[`text-${c}`, active && `mb-${margin}`]"
								class="transition-swing"
								v-text="text"
								>
								</div>
							</template>
						</v-item> -->
					</v-col>
				</v-row>
			</v-container>
		</v-card>
	</div>
</template>

<script>
	import _sPrfCountingBoxesPresentationService from "@/services/FreshProduction/PrfCountingBoxesPresentation";
	import _sHelper from "@/services/HelperService.js";

	export default {
		data() {
			return {
				items: [],
				image: "",
				text: "",
				model: null,
				classes: [
					['h1', 'Heading 1', '6rem', '300', '-.015625em', -1],
				],
			}
		},


		methods: {
			photoURL(CbpNumberDocument)
			{
				_sHelper.getPhotoWorker(CbpNumberDocument, this.$fun.getUserID())
				.then((resp) => {
					if(resp.status == 200){

						const blob = new Blob([resp.data], {
							type: "image/jpg",
						});

						let image = blob;
						var reader = new FileReader();
						reader.readAsDataURL(image);
						reader.onloadend = () => {
							this.image = reader.result;
							return reader.result;
						};
					}
				});
			},
		},

		created () {
			_sPrfCountingBoxesPresentationService.packingboxes(this.$fun.getUserID())
			.then((resp) => {
				if(resp.status == 200){
					this.items = resp.data;
					this.items.map((element) => {
						_sHelper.getPhotoWorker(element.CbpNumberDocument, this.$fun.getUserID())
						.then((resp) => {
							if(resp.status == 200){

								const blob = new Blob([resp.data], {
									type: "image/jpg",
								});

								let image = blob;
								var reader = new FileReader();
								reader.readAsDataURL(image);
								reader.onloadend = () => {
									element.photo = reader.result;
									this.image = reader.result;
								};
							}
						});
					});
					
					
					
				}
			});
		},
	}
</script>

<style scoped>
	
</style>